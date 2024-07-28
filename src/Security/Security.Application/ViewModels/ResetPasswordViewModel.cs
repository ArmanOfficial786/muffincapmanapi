namespace Security.Application.ViewModels;
public class ResetPasswordViewModel
{
    public string Token { get; set; }
    public string Password { get; set; }
    public ResetPasswordViewModel(string token, string password)
    {
        Token = token;
        Password = password;
    }
}
