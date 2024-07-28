namespace Onboarding.Domain.Events;
public class CustomerUserCreatedEvent : BaseEvent
{
    public string Username { get; set; }
    public string FullName { get; set; }
    public string? Email { get; set; }
    public string? Mobile { get; set; }
    public CustomerUserCreatedEvent(string username, string fullName, string? email, string? mobile)
    {
        Username = username;
        FullName = fullName;
        Email = email;
        Mobile = mobile;
    }
}
