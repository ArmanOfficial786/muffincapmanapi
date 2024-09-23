namespace Shared.Application.MailModels;
public class RegistrationRejectedMailModel
{
    public string UserName { get; set; }
    public string Name { get; set; }
    public string? Remarks { get; set; }
    public RegistrationRejectedMailModel(string username, string name, string? remarks)
    {
        UserName = username;
        Name = name;
        Remarks = remarks;
    }
}
