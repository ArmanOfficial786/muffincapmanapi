namespace Shared.Application.MailModels;
public class OtpMailViewModel
{
    public string Otp { get; set; }

    public OtpMailViewModel(string otp)
    {
        Otp = otp;
    }
}


