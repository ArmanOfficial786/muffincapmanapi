using MimeKit;

namespace Shared.Application.Interfaces;
public interface IEmailService
{
    Task SendEmail(string Email, string msgBodyHtml, string Subject, string[]? attachmentsPath = null);
}
