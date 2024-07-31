namespace Security.Application.ViewModels;
public class ForgotPasswordViewModel
{
    public string Username { get; set; }
    public ForgotPasswordViewModel(string username)
    {
        Username = username;
    }
}
