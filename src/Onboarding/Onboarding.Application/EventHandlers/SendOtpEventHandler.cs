using System.Net.Mail;

namespace Onboarding.Application.EventHandlers;
public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        if (notification.OtpType == OtpType.Email)
        {
            MailMessage mail = new MailMessage()
            {
                Subject = "OTP",
                Body = $"Your otp is :{notification.Otp}",
                From = new MailAddress(""),
            };
            mail.To.Add(new MailAddress(notification.OtpContact));
            SmtpClient smtpClient = new SmtpClient();
            try
            {
                smtpClient.Send(mail);
            }
            catch (Exception ex)
            {
                throw new OTPException(ex);
            }
        }
        else
        {
            
        }
        await Task.Delay(1000);
    }
}
