namespace Onboarding.Domain.Events;
public class CustomerUserCreatedEvent : BaseEvent
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
    public string? Email { get; set; }
    public string? Mobile { get; set; }
    public CustomerUserCreatedEvent(string username, string password, string fullName, string? email, string? mobile)
    {
        Username = username;
        Password = password;
        FullName = fullName;
        Email = email;
        Mobile = mobile;
    }
}
