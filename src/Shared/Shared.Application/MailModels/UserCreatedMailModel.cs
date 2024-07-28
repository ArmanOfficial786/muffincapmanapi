namespace Shared.Application.MailModels;
public class UserCreatedMailModel
{
    public string? FirstName { get; set; }
    public string PasswordLink { get; set; }
    public UserCreatedMailModel(string? firstName, string passwordLink)
    {
        FirstName = firstName;
        PasswordLink = passwordLink;
    }
}
