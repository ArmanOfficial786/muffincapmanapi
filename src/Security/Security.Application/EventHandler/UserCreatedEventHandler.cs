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
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\Security\\Security.Application", "Templates", "UserCreatedEmailTemplate.cshtml");
            var model = new UserCreatedMailModel(notification.UserName, notification.PasswordLink);
            var template = await _emailService.RenderTemplateToStringAsync(templatePath, model);
            string Subject = "User Created";
            await _emailService.SendEmail(notification.Email, template, Subject);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
