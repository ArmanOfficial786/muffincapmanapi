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
            var template = await _emailService.RenderTemplateToStringAsync(TemplatesList.UserCreatedEmail, model);
            string Subject = "User Created";
            await _emailService.SendEmail(notification.Email, template, Subject);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
