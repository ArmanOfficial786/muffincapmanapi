using Security.Domain.Entities;

namespace Shared.Domain.Entities.BaseEntities;

public abstract class AuditableEntity : BaseDatedEntity
{
    public User? EntryBy { get; private set; }
    public User? UpdatedBy { get; private set; }
    public DateTime EntryDate { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; private set; } = DateTime.UtcNow;
    public VerificationStatus VerificationStatus { get; set; }

    public void SetEntry(User? entryBy)
    {
        EntryBy = entryBy;
        this.UpdatedDate = DateTime.UtcNow;
    }

    public void SetUpdate(User? updatedBy)
    {
        UpdatedBy = updatedBy;
        this.UpdatedDate = DateTime.UtcNow;
    }
}
