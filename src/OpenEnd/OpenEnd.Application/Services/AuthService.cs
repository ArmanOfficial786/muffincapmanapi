using OpenEnd.Domain.Entities.CustomerEntites;
using Security.Application.Interfaces;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application;
using Shared.Application.Interfaces;
using BCrypter = BCrypt.Net.BCrypt;

namespace Onboarding.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenClaimsService _tokenClaimsService;
    public AuthService(IUnitOfWork unitOfWork, TokenClaimServiceResolver resolver)
    {
        _unitOfWork = unitOfWork;
        _tokenClaimsService = resolver("onboarding");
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
                User userForToken = new(company!, username, "", null, "", "", null, null);
                string branchId = userForToken.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString();
                TokenInfo tokenInfo = new(userForToken.Id, userForToken.UserName, userForToken.FullName, userForToken.Email,
                    userForToken.Company.Id, userForToken.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString(),
                    userForToken.BranchUsers.Single(bu => bu.ToDate == null).Branch.Id.ToString(), user.Customer!.Id);
                return AuthResponse.SuccessResponse(new(null, user.Email, user.UserName), await _tokenClaimsService.GetTokenAsync(tokenInfo));
            }
            return AuthResponse.Failure();
        }
        catch
        {
            return AuthResponse.Failure();
        }
    }
}
