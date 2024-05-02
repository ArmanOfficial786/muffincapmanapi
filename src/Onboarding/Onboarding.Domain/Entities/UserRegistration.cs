using Security.Domain.Entities.BaseEntities;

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
    public virtual DirtyInstitution? Institution { get; set; }

    public virtual DirtyPerson? Person { get; set; }
}

