using Microsoft.AspNetCore.Identity;
using Security.Application.Interfaces;
using Security.Application.ViewModels;

namespace Security.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;

    public AuthService(UserManager<User> userManager)
    {
        _userManager = userManager;
    }
    public AuthResponse Login(string username, string password)
    {
        _   
        return AuthResponse.SuccessResponse()
    }
}
