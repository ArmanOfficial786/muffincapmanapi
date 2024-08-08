using Microsoft.Extensions.Options;
using Shared.Application.Configuration;
using Shared.Application.Templates;

namespace Onboarding.Application.EventHandlers;
public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    private readonly IEmailService _emailSender;

    public SendOtpEventHandler(IEmailService emailSender)
    {
        _emailSender = emailSender;
    }
    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        if (notification.OtpType == OtpType.Email)
        {
            var model = new OtpMailViewModel(notification.Otp);
            var emailBody = await _emailSender.RenderTemplateToStringAsync(TemplatesList.OtpEmail, model);
            string subject = "OTP";
            await _emailSender.SendEmail(notification.OtpContact, emailBody, subject);
        }
        else
        {

        }
    }
}
