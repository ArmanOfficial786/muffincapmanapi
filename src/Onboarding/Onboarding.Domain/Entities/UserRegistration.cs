
using Common.Domain.Enums;
using Onboarding.Domain.Entities.InstitutionEntities;
using Onboarding.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities;

public class UserRegistration : AuditableEntity
{
    public long SubmissionNo { get; set; }

    public string Boid { get; set; } = null!;

    public string OtpType { get; set; } = null!;

    public string? OtpContact { get; set; }

    public Guid? PersonId { get; set; }

    public Guid? InstitutionId { get; set; }

    public int? ReferrerTypeId { get; set; }

    public Status Status { get; set; }
    public virtual DirtyInstitution? Institution { get; set; }

    public virtual DirtyPerson? Person { get; set; }
}

