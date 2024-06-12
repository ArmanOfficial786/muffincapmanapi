namespace Onboarding.Domain.Events;
public class SendOtpEvent : BaseEvent
{
    public string Otp { get; set; }
    public OtpType? OtpType { get; set; }
    public string OtpContact { get; set; }

    public SendOtpEvent(string otp, OtpType? otpType, string otpContact)
    {
        Otp = otp;
        OtpType = otpType;
        OtpContact = otpContact;
    }
}
