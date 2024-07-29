namespace Shared.Application.MailModels;
public class PasswordResetMailModel
{
    public string Name { get; set; }
    public string Username { get; set; }
    public Uri Link { get; set; }
    public PasswordResetMailModel(string name, string username, Uri link)
    {
        Name = name;
        Username = username;
        Link = link;
    }
}
