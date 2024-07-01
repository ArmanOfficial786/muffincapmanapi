using Microsoft.Extensions.Logging;
using Shared.Application.Interfaces;
using MimeKit;
using Shared.Application.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;

namespace Shared.Infrastructure.Services;
public class EmailService : IEmailService
{
    private readonly MailConfig _mailConfig;
    public EmailService(IOptions<MailConfig> mailConfig)
    {
        _mailConfig = mailConfig.Value;
    }
    public void SendEmail(MimeMessage message)
    {
        message.From.Add(new MailboxAddress("HR Manager", _mailConfig.EmailUserName));
        using (var client = new SmtpClient())
        {
            try
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                client.Connect(_mailConfig.EmailHost, _mailConfig.EmailPort, SecureSocketOptions.Auto);
                client.Authenticate(_mailConfig.EmailUserName, _mailConfig.EmailPassword);
                client.Send(message);
                client.Disconnect(true);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
    public void SendEmail(string Email, string msgBodyHtml, string Subject, string[]? attachmentsPath = null)
    {
        var message = new MimeMessage();
        message.To.Add(new MailboxAddress("", Email));
        message.Subject = Subject;

        var builder = new BodyBuilder();
        builder.HtmlBody = msgBodyHtml;
        if (attachmentsPath != null)
        {
            foreach (var item in attachmentsPath)
            {
                if (File.Exists(item))
                    builder.Attachments.Add(item);
            }

        }
        message.Body = builder.ToMessageBody();
        SendEmail(message);
    }
}
