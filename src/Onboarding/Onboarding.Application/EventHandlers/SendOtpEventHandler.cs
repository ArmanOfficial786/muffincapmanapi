using Microsoft.Extensions.Options;
using Shared.Application.Configuration;
using Shared.Application.Templates;

namespace Onboarding.Application.EventHandlers;
public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    private readonly IEmailService _emailSender;
    private readonly MailConfig _mailConfig;

    public SendOtpEventHandler(IEmailService emailSender, IOptions<MailConfig> mailOptions)
    {
        _emailSender = emailSender;
        _mailConfig = mailOptions.Value;
    }
    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        if (notification.OtpType == OtpType.Email)
        {
            try
            {
                var model = new OtpMailViewModel(notification.Otp);
                var emailBody = await _emailSender.RenderTemplateToStringAsync(TemplatesList.OtpEmail, model);
                string subject = "OTP";
                await _emailSender.SendEmail(notification.OtpContact, emailBody, subject);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
        }
        else
        {

        }
    }
}
