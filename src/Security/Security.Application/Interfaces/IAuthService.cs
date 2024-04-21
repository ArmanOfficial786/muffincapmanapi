using Security.Application.ViewModels;

namespace Security.Application.Interfaces;

public interface IAuthService
{
    AuthResponse Login(string username, string password);
}
