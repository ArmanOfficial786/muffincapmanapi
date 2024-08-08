namespace Onboarding.Domain.Entities;
public class OTP : BaseEntity
{
    [MaxLength(256)]
    public string Otp { get; set; }
    public OTPStatus Status { get; set; } = 0;
    public int AttemptCount { get; set; } = 0;
    public DateTime IssuedOn { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresOn { get; set; }
    public UserRegistration UserRegistration { get; set; }

    public OTP(string otp,
        UserRegistration userRegistration,
        DateTime expiresOn)
    {
        Otp = otp;
        UserRegistration = userRegistration;
        ExpiresOn = expiresOn;
    }
#pragma warning disable CS8618
    private OTP() { }
    public void UpdateStatus(OTPStatus oTPStatus)
    {
        Status = oTPStatus;
    }
}
