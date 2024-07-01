using MimeKit;

namespace Shared.Application.Interfaces;
public interface IEmailService
{
    void SendEmail(MimeMessage message);
    void SendEmail(string Email, string msgBodyHtml, string Subject, string[]? attachmentsPath = null);
}
