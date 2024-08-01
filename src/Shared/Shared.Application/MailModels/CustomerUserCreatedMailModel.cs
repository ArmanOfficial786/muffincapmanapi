namespace Shared.Application.MailModels;
public class CustomerUserCreatedMailModel
{
    public string UserName { get; set; }
    public string Name { get; set; }
    public Uri Link { get; set; }
    public CustomerUserCreatedMailModel( string userName, string name, Uri link)
    {
        UserName = userName;
        Name = name;
        Link = link;
    }
}
