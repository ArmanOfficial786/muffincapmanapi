namespace Onboarding.Domain.Events;
public class CustomerUserCreatedEvent : BaseEvent
{
    public string Username { get; set; }
    public string FullName { get; set; }
    public string? Email { get; set; }
    public string? Mobile { get; set; }
    public string Token { get; set; }
    public CustomerUserCreatedEvent(string username, string fullName, string? email, string? mobile, string token)
    {
        Username = username;
        FullName = fullName;
        Email = email;
        Mobile = mobile;
        Token = token;
    }
}
