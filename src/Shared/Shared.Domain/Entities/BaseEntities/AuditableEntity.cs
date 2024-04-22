using Shared.Domain.Enums;

namespace Shared.Domain.Entities.BaseEntities;

public abstract class AuditableEntity : BaseEntity
{
    [ForeignKey("EntryBy")]
    public Guid EntryById { get; set; }
    public DateTime EntryDate { get; set; } = DateTime.Now;
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
    public DateTime? ToDate { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
}
