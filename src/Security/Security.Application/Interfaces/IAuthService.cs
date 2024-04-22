using Security.Application.ViewModels;

namespace Security.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> Login(string username, string password);
}
