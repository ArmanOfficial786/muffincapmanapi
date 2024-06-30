using System.Net.Mail;

namespace Onboarding.Application.EventHandlers;
public class CustomerUserCreatedEventHandler : INotificationHandler<CustomerUserCreatedEvent>
{
    public async Task Handle(CustomerUserCreatedEvent notification, CancellationToken cancellationToken)
    {
        //var mail = new MailMessage()
        //{
        //    Subject = "User Created",
        //    Body = $"User created with username: {notification.Username} and password: {notification.Password}",
        //    From = new MailAddress(""),
        //};
        //mail.To.Add(new MailAddress(notification.Email!));
        //var smtpClient = new SmtpClient();
        try
        {
            //smtpClient.Send(mail);
        }
        catch (Exception ex)
        {
            throw new OTPException(ex);
        }
        await Task.Delay(1000);
    }
}

