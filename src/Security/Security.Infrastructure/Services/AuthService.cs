using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Security.Application.Interfaces;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application;
using Shared.Application.Interfaces;
using Shared.Domain.DTOs;
using UserVM = Security.Application.ViewModels.AuthUser;

namespace Security.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenClaimsService _tokenClaimService;

    public AuthService(
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        SignInManager<User> signInManager,
        ITokenClaimsService tokenClaimService
    )
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _tokenClaimService = tokenClaimService;
    }

    public Task<Response<string>> ForgotPassword(string username)
    {
        throw new NotImplementedException();
    }

    public async Task<AuthResponse> Login(string username, string password)
    {
        try
        {
            var result = await _signInManager.PasswordSignInAsync(username, password, false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                return AuthResponse.Failure();
            }

            var user = await _userManager.Users.Include(user => user.Company)
                .Include(user => user.BranchUsers).ThenInclude(bu => bu.Branch).ThenInclude(b => b.Agent)
                .SingleOrDefaultAsync(user => user.UserName == username);
            if (user == null)
            {
                return AuthResponse.Failure();
            }
            TokenInfo tokenInfo = new(user.Id, user.UserName, user.FullName, user.Email, user.Company.Id,
                    user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString(),
                    user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Id.ToString(), null);

            var token = await _tokenClaimService.GetTokenAsync(tokenInfo);

            var userVM = new UserVM(user!.FullName, user.Email, user.UserName);

            return AuthResponse.SuccessResponse(userVM, token);
        }
        catch
        {
            return AuthResponse.Failure();
        }
    }

    public Task<Response<string>> ResetPassword(string token, string password)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> SetPassword(string token, string password)
    {
        throw new NotImplementedException();
    }
}
