namespace Shared.Application.MailModels;
public class UserCreatedMailModel
{
    public string? FirstName { get; set; }
    public string Username { get; set; }
    public string PasswordLink { get; set; }
    public UserCreatedMailModel(string? firstName, string username, string passwordLink)
    {
        FirstName = firstName;
        Username = username;
        PasswordLink = passwordLink;
    }
}
