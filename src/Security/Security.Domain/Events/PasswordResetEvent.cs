namespace Security.Domain.Events;
public class PasswordResetEvent : BaseEvent
{
    public string Name { get; set; }
    public string? UserName { get; set; }
    public string Email { get; set; }
    public string PasswordLink { get; set; }

    public PasswordResetEvent(string name, string? userName, string email, string passwordLink)
    {
        Name = name;
        UserName = userName;
        Email = email;
        PasswordLink = passwordLink;
    }
}
