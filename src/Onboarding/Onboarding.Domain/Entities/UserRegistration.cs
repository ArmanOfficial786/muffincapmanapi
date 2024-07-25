namespace Onboarding.Domain.Entities;

public class UserRegistration : AuditableEntity
{
    [Key]
    public long SubmissionNo { get; set; }
    [MaxLength(16)]
    public string Boid { get; set; } = null!;

    public OtpType OtpType { get; set; }

    [MaxLength(320)]
    public string? OtpContact { get; set; }

    public int? ReferrerTypeId { get; set; }

    public Status Status { get; set; } = Status.Active;
    public Agent? Agent { get; set; }
    public virtual DirtyInstitution? Institution { get; set; }

    public virtual DirtyPerson? Person { get; set; }
    public readonly List<OTP> _otps = new();
    public IReadOnlyCollection<OTP> Otps => _otps.AsReadOnly();
    public Company Company { get; set; }
#pragma warning disable CS8618
    private UserRegistration() { }

    public UserRegistration(long submissionNo,
        string boid,
        OtpType otpType,
        string? otpContact,
        int? referrerTypeId,
        Status status,
        VerificationStatus verificationStatus,
        Agent? agent,
        Company company)
    {
        SubmissionNo = submissionNo;
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        ReferrerTypeId = referrerTypeId;
        Status = status;
        VerificationStatus = verificationStatus;
        Agent = agent;
        Company = company;
    }

    public void Submit()
    {
        VerificationStatus = VerificationStatus.Submitted;
    }
    public void Approved()
    {
        VerificationStatus = VerificationStatus.Approved;
    }

    public void SetPerson(DirtyPerson person)
    {
        Person = person;
    }
    public void SetInstitution(DirtyInstitution institution)
    {
        Institution = institution;
    }

    public void updatePerson(DirtyPerson person)
    {
        Person = person;
    }

    public void saveOTP(OTP otp)
    {
        _otps.Add(otp);
    }
}

