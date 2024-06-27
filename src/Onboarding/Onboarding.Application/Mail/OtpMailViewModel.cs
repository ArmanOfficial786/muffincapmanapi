namespace Onboarding.Application.Mail;
public class OtpMailViewModel
{
    public string RecipientName { get; set; }
    public string Otp { get; set; }

    public OtpMailViewModel(string recipientName, string otp)
    {
        RecipientName = recipientName;
        Otp = otp;
    }
}


