using Microsoft.Extensions.Options;
using Shared.Application.Configuration;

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
            var model = new CustomerUserCreatedMailModel(notification.Token, notification.Username, notification.FullName, _mailConfig.ClientURL);
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\Onboarding\\Onboarding.Application", "Templates", "CustomerUserCreatedEmail.cshtml");
            var emailBody = await _emailSender.RenderTemplateToStringAsync(templatePath, model);
            string subject = "Account Created";
            await _emailSender.SendEmail(notification.Email, emailBody, subject);
        }
        else
        {

        }
    }
}

