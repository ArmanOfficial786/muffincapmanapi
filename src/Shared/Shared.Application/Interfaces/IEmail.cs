namespace Shared.Application.Interfaces;
public interface IEmail
{
    Task<string> SendMail(string email);
}
