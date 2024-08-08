namespace Security.Application.ViewModels;
public class ResetPasswordViewModel
{
    public string Token { get; set; }
    public string Password { get; set; }
    public string? Username { get; set; }
    public ResetPasswordViewModel(string token, string password, string? username)
    {
        Token = token;
        Password = password;
        Username = username;
    }
}
