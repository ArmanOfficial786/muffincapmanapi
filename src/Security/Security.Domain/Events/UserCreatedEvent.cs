namespace Security.Domain.Events;
public class UserCreatedEvent : BaseEvent
{
    public string? UserName { get; set; }
    public string Email { get; set; }
    public string PasswordLink { get; set; }

    public UserCreatedEvent(string? userName, string email, string passwordLink)
    {
        UserName = userName;
        Email = email;
        PasswordLink = passwordLink;
    }
}
