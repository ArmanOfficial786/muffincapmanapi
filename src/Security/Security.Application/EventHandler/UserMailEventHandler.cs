namespace Security.Application.EventHandler;
public class UserMailEventHandler :INotificationHandler<UserMailEvent>
{
    private readonly IEmailService _emailService;
    public UserMailEventHandler(IEmailService emailService)
    {
        _emailService = emailService;
    }
    public async Task Handle(UserMailEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            string sample = "User has been created";
            string Subject = "User Created";
            await _emailService.SendEmail(notification.Email, sample, Subject);
        }catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
