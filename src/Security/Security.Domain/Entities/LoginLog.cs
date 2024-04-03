namespace Security.Domain.Entities;
public class LoginLog(User user, string ipAddress, string macAddress, string clientAgent)
{
    public int Id { get; set; }
    public User? User { get; set; } = user;
    public string IpAddress { get; set; } = ipAddress;
    public string MacAddress { get; set; } = macAddress;
    public string ClientAgent { get; set; } = clientAgent;
    public string? OS { get; set; }
    public DateTime LoginDate { get; set; } = DateTime.Now;
}
