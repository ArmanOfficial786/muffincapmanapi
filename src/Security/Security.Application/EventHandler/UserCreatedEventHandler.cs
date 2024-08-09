using Shared.Application.Templates;

namespace Security.Application.EventHandler;
public class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    private readonly IEmailService _emailService;
    public UserCreatedEventHandler(IEmailService emailService)
    {
        _emailService = emailService;
    }
    public async Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var model = new UserCreatedMailModel(notification.Name.Split(" ")[0], notification.UserName!, notification.PasswordLink);
            string Subject = "User Created";
            await _emailService.SendEmail<UserCreatedMailModel>(notification.Email, Subject, TemplatesList.UserCreatedEmail, model);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
