using Microsoft.Extensions.Logging;

namespace Onboarding.Application.EventHandlers;

public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    private readonly IEmailService _emailSender;
    private readonly ILogger<SendOtpEventHandler> _logger;

    public SendOtpEventHandler(IEmailService emailSender, ILogger<SendOtpEventHandler> logger)
    {
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        if (notification.OtpType == OtpType.Email)
        {
            try
            {
                var model = new OtpMailViewModel(notification.Otp);
                _logger.LogInformation("generating email body for {0}", notification.OtpContact);
                string subject = "OTP";
                await _emailSender.SendEmail<OtpMailViewModel>(
                    notification.OtpContact,
                    subject,
                    TemplatesList.OtpEmail,
                    model
                );
                _logger.LogInformation("email sent successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "error occured {0}",
                    ex.InnerException != null ? ex.InnerException.Message : ex.Message
                );
            }
        }
        else { }
    }
}
