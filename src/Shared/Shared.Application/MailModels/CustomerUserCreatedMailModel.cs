namespace Shared.Application.MailModels;
public class CustomerUserCreatedMailModel
{
    public string Token { get; set; }
    public string UserName { get; set; }
    public string Name { get; set; }
    public string ClientURL { get; set; }
    public Uri Link => new (ClientURL + $"/newuser?token={Token}");
    public CustomerUserCreatedMailModel(string token, string userName, string name, string clientUrl)
    {
        Token = token;
        UserName = userName;
        Name = name;
        ClientURL = clientUrl;
    }
}
