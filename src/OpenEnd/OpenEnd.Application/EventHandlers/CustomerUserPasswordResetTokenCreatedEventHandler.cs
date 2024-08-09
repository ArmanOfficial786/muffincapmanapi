using Microsoft.Extensions.Options;
using OpenEnd.Domain.Events;
using Shared.Application.Configuration;
using Shared.Application.Interfaces;
using Shared.Application.MailModels;
using Shared.Application.Templates;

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
            var model = new PasswordResetMailModel(
                notification.FullName,
                notification.Username,
                new Uri(_mailConfig.ClientURL + string.Format(_mailConfig.ClientResetPasswordUrl, notification.Token))
            );
            string subject = "Reset Password";
            await _emailSender.SendEmail<PasswordResetMailModel>(notification.Email, subject, TemplatesList.CustomerUserForgotPasswordEmail, model);
        }
        else
        {

        }
    }
}
