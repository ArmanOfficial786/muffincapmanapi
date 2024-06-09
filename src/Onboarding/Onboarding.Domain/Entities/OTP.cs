namespace Onboarding.Domain.Entities;
public class OTP : BaseEntity
{
    [MaxLength(4)]
    public string Otp { get; set; }
    public OTPStatus Status { get; set; } = 0;
    public int AttemptCount { get; set; } = 0;
    public DateTime IssuedOn { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresOn { get; set; } = DateTime.UtcNow.AddMinutes(30);
    public UserRegistration UserRegistration { get; set; }

    public OTP(string otp,
        UserRegistration userRegistration)
    {
        Otp = otp;
        UserRegistration = userRegistration;
    }
#pragma warning disable CS8618
    private OTP() { }
    public void UpdateStatus(OTPStatus oTPStatus)
    {
        Status = oTPStatus;
    }
}
