using Microsoft.AspNetCore.Identity;
using Security.Application.Interfaces;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using AuthResponse = Security.Application.ViewModels.AuthResponse;
using UserVM = Security.Application.ViewModels.AuthUser;

namespace Security.Application.Services;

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
    public async Task<AuthResponse> Login(string username, string password)
    {
        try
        {
            SignInResult result = await _signInManager.PasswordSignInAsync(username, password, false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                return AuthResponse.Failure();
            }

            var user = await _userManager.FindByNameAsync(username);
            var token = await _tokenClaimService.GetTokenAsync(user!);

            var userVM = new UserVM(user!.FullName, user.Email, user.UserName);

            return AuthResponse.SuccessResponse(userVM, token);
        }
        catch
        {
            return AuthResponse.Failure();
        }
    }
}
