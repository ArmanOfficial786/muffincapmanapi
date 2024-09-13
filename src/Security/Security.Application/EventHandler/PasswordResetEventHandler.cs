using Shared.Application.Templates;

namespace Security.Application.EventHandler;
public class PasswordResetEventHandler : INotificationHandler<PasswordResetEvent>
{
    private readonly IEmailService _emailService;
    public PasswordResetEventHandler(IEmailService emailService)
    {
        _emailService = emailService;
    }
    public async Task Handle(PasswordResetEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var model = new PasswordResetMailModel(notification.Name, notification.UserName!, new Uri(notification.PasswordLink));
            string Subject = "Password Reset";
            await _emailService.SendEmail<PasswordResetMailModel>(notification.Email, Subject, TemplatesList.UserForgotPasswordEmail, model);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
