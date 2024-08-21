namespace Security.Application.ViewModels;
public class LoginViewModel
{
    public string Username { get; set; }
    public string Password { get; set; }
    public int CompanyId { get; set; }

    public LoginViewModel(string username, string password, int companyId)
    {
        Username = username;
        Password = password;
        CompanyId = companyId;
    }
}
