namespace Security.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> Login(string username, string password, int companyId);
    Task<Response<string>> ForgotPassword(string username);
    Task<Response<string>> ResetPassword(string token, string password, string? username);
    Task<Response<string>> SetPassword(string token, string password, string? username);
}
