namespace Security.Domain.Entities;
public class LoginLog
{
    public int Id { get; private set; }
    public User User { get; private set; }
    public string IpAddress { get; private set; }
    public string? MacAddress { get; private set; }
    public string ClientAgent { get; private set; }
    public string? OS { get; private set; }
    public DateTime LoginDate { get; private set; } = DateTime.UtcNow;

    public LoginLog(User user, string ipAddress, string macAddress, string clientAgent)
    {
        User = user;
        IpAddress = ipAddress;
        MacAddress = macAddress;
        ClientAgent = clientAgent;
    }

#pragma warning disable CS8618
    public LoginLog() { }
}
