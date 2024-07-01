namespace Onboarding.Application.EventHandlers;
public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IEmailService _emailSender;

    public SendOtpEventHandler(IServiceProvider serviceProvider, IEmailService emailSender)
    {
        _serviceProvider = serviceProvider;
        _emailSender = emailSender;
    }
    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        if (notification.OtpType == OtpType.Email)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var templateRenderer = scope.ServiceProvider.GetRequiredService<RazorMailToStringRenderer>();

                var model = new OtpMailViewModel(notification.OtpContact,
                    notification.Otp);

                string basePath = AppDomain.CurrentDomain.BaseDirectory;

                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\Onboarding\\Onboarding.Application", "Mail", "EmailFormat.cshtml");
                var emailBody = await templateRenderer.RenderTemplateToStringAsync(templatePath, model);
                string subject = "OTP";
                _emailSender.SendEmail(notification.OtpContact, emailBody, subject);
            }
        }
        else
        {

        }
        await Task.Delay(0);
    }
}
