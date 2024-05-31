namespace Onboarding.Domain.Entities;
public class OTP: BaseEntity
{
    [MaxLength(4)]
    public string Otp { get; set; }
    public OTPStatus Status { get; set; }
    public int AttemptCount { get; set; }
    public DateTime IssuedOn { get; set; }
    public DateTime ExpiresOn { get; set; }
    public UserRegistration UserRegistration { get; set; }

    public OTP(string otp,
        OTPStatus status,
        int attemptCount,
        DateTime issuedOn,
        DateTime expiresOn,
        UserRegistration userRegistration)
    {
        Otp = otp;
        Status = status;
        AttemptCount = attemptCount;
        IssuedOn = issuedOn;
        ExpiresOn = expiresOn;
        UserRegistration = userRegistration;
    }
#pragma warning disable CS8618
    private OTP() { }
}
