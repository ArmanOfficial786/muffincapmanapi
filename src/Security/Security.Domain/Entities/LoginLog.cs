namespace Security.Domain.Entities;
public class LoginLog
{
    public int Id { get; set; }
    public User? User { get; set; }
    public string IpAddress { get; set; }
    public string MacAddress { get; set; }
    public string ClientAgent { get; set; }
    public string? OS { get; set; }
    public DateTime LoginDate { get; set; } = DateTime.Now;
    public LoginLog(User user, string ipAddress, string macAddress, string clientAgent)
    {
        User = user;
        IpAddress = ipAddress;
        MacAddress = macAddress;
        ClientAgent = clientAgent;
    }
}
