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

    public Status Status { get; set; }
    public Company Company { get; set; }
    public Scheme Scheme { get; set; }
    public virtual DirtyInstitution? Institution { get; set; }

    public virtual DirtyPerson? Person { get; set; }


    public UserRegistration(long submissionNo,
        string boid,
        OtpType otpType,
        string? otpContact,
        int? referrerTypeId,
        Status status,
        VerificationStatus verificationStatus,
        Company company,
        Scheme scheme)
    {
        SubmissionNo = submissionNo;
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        ReferrerTypeId = referrerTypeId;
        Status = status;
        VerificationStatus = verificationStatus;
        Company = company;
        Scheme = scheme;
    }

#pragma warning disable CS8618
    public UserRegistration() { }
    public void submitUserRegistration(VerificationStatus verificationStatus)
    {
        VerificationStatus = verificationStatus;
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
}

