namespace Shared.Application.Configuration;
public class MailConfig
{
    public string EmailHost { get; set; } = "";
    public int EmailPort { get; set; } = 0;
    public string EmailUserName { get; set; } = "";
    public string EmailPassword { get; set; } = "";
}
