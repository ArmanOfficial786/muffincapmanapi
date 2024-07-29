using Microsoft.Extensions.Options;
using OpenEnd.Domain.Events;
using Shared.Application.Configuration;
using Shared.Application.Interfaces;
using Shared.Application.MailModels;

namespace OpenEnd.Application.EventHandlers;
public class CustomerUserPasswordResetTokenCreatedEventHandler : INotificationHandler<CustomerUserPasswordResetTokenCreatedEvent>
{
    private readonly IEmailService _emailSender;
    private readonly MailConfig _mailConfig;
    public CustomerUserPasswordResetTokenCreatedEventHandler(IEmailService emailSender, IOptions<MailConfig> options)
    {
        _emailSender = emailSender;
        _mailConfig = options.Value;
    }
    public async Task Handle(CustomerUserPasswordResetTokenCreatedEvent notification, CancellationToken cancellationToken)
    {
        if (notification.Email != null)
        {
            try
            {
                var u = new Uri(_mailConfig.ClientURL + $"/reset-password?token={notification.Token}");
                var model = new PasswordResetMailModel(
                    notification.FullName,
                    notification.Username,
                    new Uri(_mailConfig.ClientURL + $"/reset-password?token={notification.Token}")
                );
                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\OpenEnd\\OpenEnd.Application", "Templates", "CustomerUserForgotPasswordEmail.cshtml");
                var emailBody = await _emailSender.RenderTemplateToStringAsync(templatePath, model);
                string subject = "Reset Password";
                await _emailSender.SendEmail(notification.Email, emailBody, subject);
            } catch (Exception ex)
            {
                string msg = ex.Message;
            }
        }
        else
        {

        }
    }
}
