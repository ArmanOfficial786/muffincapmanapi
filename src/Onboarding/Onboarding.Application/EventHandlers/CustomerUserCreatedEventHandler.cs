using Microsoft.Extensions.Options;
using Shared.Application.Configuration;
using Shared.Application.Templates;

namespace Onboarding.Application.EventHandlers;
public class CustomerUserCreatedEventHandler : INotificationHandler<CustomerUserCreatedEvent>
{
    private readonly IEmailService _emailSender;
    private readonly MailConfig _mailConfig;
    public CustomerUserCreatedEventHandler(IEmailService emailSender, IOptions<MailConfig> options)
    {
        _emailSender = emailSender;
        _mailConfig = options.Value;
    }
    public async Task Handle(CustomerUserCreatedEvent notification, CancellationToken cancellationToken)
    {
        if (notification.Email != null)
        {
            CustomerUserCreatedMailModel model = new(
                notification.Username,
                notification.FullName,
                new Uri(_mailConfig.ClientURL + string.Format(_mailConfig.ClientNewUserUrl, notification.Token))
            );
            string emailBody = await _emailSender.RenderTemplateToStringAsync(TemplatesList.CustomerUserCreatedEmail, model);
            string subject = "Account Created";
            await _emailSender.SendEmail(notification.Email, emailBody, subject);
        }
        else
        {

        }
    }
}

