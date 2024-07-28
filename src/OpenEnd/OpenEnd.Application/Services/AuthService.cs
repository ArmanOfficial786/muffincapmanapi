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

namespace Onboarding.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenClaimsService _tokenClaimsService;
    private readonly AppConfig _appConfig;
    public AuthService(IUnitOfWork unitOfWork, TokenClaimServiceResolver resolver, IOptions<AppConfig> appConfig)
    {
        _unitOfWork = unitOfWork;
        _tokenClaimsService = resolver("onboarding");
        _appConfig = appConfig.Value;
}

    public async Task<Response<string>> ForgotPassword(string username)
    {
        try
        {
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();

            CustomerUser? customerUser = await customerUserRepo.GetSingleOrDefaultAsync(x => x.UserName == username, false);
            if(customerUser != null) {
                customerUser.AddPasswordResetToken(GetPasswordResetToken(),
                    DateTime.UtcNow
                        .AddDays(_appConfig.FormattedPasswordSetTokenLifeTime.Day)
                        .AddHours(_appConfig.FormattedPasswordSetTokenLifeTime.Hour)
                        .AddMinutes(_appConfig.FormattedPasswordSetTokenLifeTime.Minute));
            }
            //TODO add event to send password resend link
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Password reset link sent.");
        }
        catch(Exception ex)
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
                    company!.Id, null, null, user.Customer!.Id);
                return AuthResponse.SuccessResponse(new(null, user.Email, user.UserName), await _tokenClaimsService.GetTokenAsync(tokenInfo));
            }
            return AuthResponse.Failure();
        }
        catch
        {
            return AuthResponse.Failure();
        }
    }

    public async Task<Response<string>> ResetPassword(string token, string password)
    {
        try
        {
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();
            CustomerUser? customerUser = await customerUserRepo.GetSingleOrDefaultAsync(x => x.PasswordResetToken == token, false);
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

    public async Task<Response<string>> SetPassword(string token, string password)
    {
        try
        {
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();
            CustomerUser? customerUser = await customerUserRepo.GetSingleOrDefaultAsync(x => x.PasswordResetToken == token, false);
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
