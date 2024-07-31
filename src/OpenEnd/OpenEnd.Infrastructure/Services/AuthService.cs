using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using OpenEnd.Domain.Entities.CustomerEntites;
using Security.Application.Interfaces;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Configuration;
using Shared.Application;
using Shared.Application.Interfaces;
using BCrypter = BCrypt.Net.BCrypt;
using Common.Domain.Entities.PersonEntities;
using Common.Domain.Entities.InstitutionEntities;
using Shared.Domain.Enums;
using OpenEnd.Domain.Events;
using Shared.Domain.DTOs;
using Shared.Domain.Constants;

namespace Onboarding.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenClaimsService _tokenClaimsService;
    private readonly AppConfig _appConfig;
    private readonly IHashService _hashService;
    public AuthService(IUnitOfWork unitOfWork, ITokenClaimsService tokenClaimsService,
        IOptions<AppConfig> appConfig, IHashService hashService)
    {
        _unitOfWork = unitOfWork;
        _tokenClaimsService = tokenClaimsService;
        _appConfig = appConfig.Value;
        _hashService = hashService;
    }

    public async Task<Response<string>> ForgotPassword(string username)
    {
        try
        {
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();
            var personRepo = _unitOfWork.Repository<Person>();
            var institutionRepo = _unitOfWork.Repository<Institution>();

            string? name = "", mobile = "", email = "", token = "", hashedToken = "";

            CustomerUser? customerUser = customerUserRepo
                .GetAll(x => x.UserName == username || x.Email == username, null, x => x.Customer.Person, x => x.Customer.Institution)
                .SingleOrDefault();
            if (customerUser != null)
            {
                if (customerUser.Customer.Person != null)
                {
                    Person person = personRepo
                        .GetAll(x => x.Id == customerUser.Customer.Person.Id, null, x => x.ContactInfos)
                        .SingleOrDefault()!;
                    name = $"{person.FirstName} {person.MiddleName} {person.LastName}";
                    mobile = person.ContactInfos.Single(x => x.ContactType == ContactType.Mobile).ContactValue;
                    email = person.ContactInfos.Single(x => x.ContactType == ContactType.Email).ContactValue;
                }
                else if (customerUser.Customer.Institution != null)
                {
                    Institution inst = institutionRepo
                        .GetAll(x => x.Id == customerUser.Customer.Institution.Id, null, x => x.InstitutionContacts)
                        .SingleOrDefault()!;
                    name = inst.Name;
                    mobile = inst.InstitutionContacts.Single(x => x.ContactType == ContactType.Mobile).ContactValue;
                    email = inst.InstitutionContacts.Single(x => x.ContactType == ContactType.Email).ContactValue;
                }
                token = GetPasswordResetToken();
                hashedToken = _hashService.GetSHA256Hash(token);
                customerUser.AddPasswordResetToken(hashedToken,
                    DateTime.UtcNow
                        .AddDays(_appConfig.FormattedPasswordSetTokenLifeTime.Day)
                        .AddHours(_appConfig.FormattedPasswordSetTokenLifeTime.Hour)
                        .AddMinutes(_appConfig.FormattedPasswordSetTokenLifeTime.Minute));

                CustomerUserPasswordResetTokenCreatedEvent _event = new(username, name, email, mobile, token);
                customerUser.AddDomainEvent(_event);
            }

            await _unitOfWork.SaveChangesAsync();

            return Response<string>.SuccessResponse("Password reset link sent.");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    public async Task<AuthResponse> Login(string username, string password)
    {
        try
        {
            IRepository<CustomerUser> customerUserRepo = _unitOfWork.Repository<CustomerUser>();
            IRepository<Company> companyRepo = _unitOfWork.Repository<Company>();

            CustomerUser? user = customerUserRepo
                .GetAll(x => x.UserName == username, null, x => x.Customer)
                .FirstOrDefault();
            if (user != null && BCrypter.Verify(password, user.PasswordHash))
            {
                //TODO implement company later
                Company? company = await companyRepo.GetSingleOrDefaultAsync(x => x.Id == 1, false);
                TokenInfo tokenInfo = new(user.Id, username, null, user.Email,
                    company!.Id, null, null, user.Customer.Id);
                return AuthResponse.SuccessResponse(new(null, user.Email, user.UserName), await _tokenClaimsService.GetTokenAsync(tokenInfo));
            }
            return AuthResponse.Failure();
        }
        catch
        {
            return AuthResponse.Failure();
        }
    }

    public async Task<Response<string>> ResetPassword(string token, string password, string? username)
    {
        try
        {
            string hashedToken = _hashService.GetSHA256Hash(token);
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();
            CustomerUser? customerUser = await customerUserRepo.GetSingleOrDefaultAsync(x => x.PasswordResetToken == hashedToken, false);
            if (customerUser == null || customerUser.PasswordResetTokenExpiry < DateTime.UtcNow)
            {
                return Response<string>.FailureResponse(Errors.PasswordResetFailed);
            }
            customerUser.Update(customerUser.UserName, BCrypter.HashPassword(password));
            customerUser.RemovePasswordResetToken();
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse(Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    public async Task<Response<string>> SetPassword(string token, string password, string? username)
    {
        try
        {
            string hashedToken = _hashService.GetSHA256Hash(token);
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();
            CustomerUser? customerUser = await customerUserRepo.GetSingleOrDefaultAsync(x => x.PasswordResetToken == hashedToken, false);
            if (customerUser == null || customerUser.PasswordHash != null || customerUser.PasswordResetTokenExpiry < DateTime.UtcNow)
            {
                return Response<string>.FailureResponse(Errors.PasswordResetFailed);
            }
            customerUser.Update(customerUser.UserName, BCrypter.HashPassword(password));
            customerUser.RemovePasswordResetToken();
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse(Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    private static string GetPasswordResetToken()
    {
        char[] chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
        int size = 64;
        byte[] data = new byte[4 * size];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(data);
        }
        StringBuilder result = new StringBuilder(size);
        for (int i = 0; i < size; i++)
        {
            var rnd = BitConverter.ToUInt32(data, i * 4);
            var idx = rnd % chars.Length;

            result.Append(chars[idx]);
        }

        return result.ToString();
    }
}
