using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Onboarding.Application.Mail;
using Shared.Application.Configuration;

namespace Onboarding.Application.EventHandlers;
public class SendOtpEventHandler : INotificationHandler<SendOtpEvent>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SendOtpEventHandler> _logger;
    private readonly MailConfig _mailConfig;

    public SendOtpEventHandler(IServiceProvider serviceProvider, ILogger<SendOtpEventHandler> logger, MailConfig mailConfig)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _mailConfig = mailConfig;
    }
    public async Task Handle(SendOtpEvent notification, CancellationToken cancellationToken)
    {
        if (notification.OtpType == OtpType.Email)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var templateRenderer = scope.ServiceProvider.GetRequiredService<RazorMailToStringRenderer>();

                var model = new OtpMailViewModel(notification.OtpContact,
                    notification.Otp);

                string basePath = AppDomain.CurrentDomain.BaseDirectory;

                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\Onboarding\\Onboarding.Application", "Mail", "EmailFormat.cshtml");
                var emailBody = await templateRenderer.RenderTemplateToStringAsync(templatePath, model);



                var mail = new MailMessage()
                {
                    Subject = "OTP",
                    Body = emailBody,
                    IsBodyHtml = true,
                    From = new MailAddress("address@gmail.com")
                };

                mail.To.Add(new MailAddress(notification.OtpContact));

                using (var smtpClient = new SmtpClient())
                {
                    try
                    {
                        await smtpClient.SendMailAsync(mail);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending OTP email.");
                        throw new OTPException(ex);
                    }
                }
            }
            //var mail = new MailMessage()
            //{
            //    Subject = "OTP",
            //    Body = $"Your otp is :{notification.Otp}",
            //    From = new MailAddress(""),
            //};
            //mail.To.Add(new MailAddress(notification.OtpContact));
            //var smtpClient = new SmtpClient();
            //try
            //{
            //    smtpClient.Send(mail);
            //}
            //catch (Exception ex)
            //{
            //    throw new OTPException(ex);
            //}
        }
        else
        {

        }
        await Task.Delay(1000);
    }
}
