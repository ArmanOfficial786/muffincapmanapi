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
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\Onboarding\\Onboarding.Application", "Templates", "EmailFormat.cshtml");
            var emailBody = await _emailSender.RenderTemplateToStringAsync(templatePath, model);
            string subject = "OTP";
            await _emailSender.SendEmail(notification.OtpContact, emailBody, subject);
        }
        else
        {

        }
        await Task.Delay(0);
    }
}
