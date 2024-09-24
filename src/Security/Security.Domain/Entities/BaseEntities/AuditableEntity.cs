namespace Security.Domain.Entities.BaseEntities;

public abstract class AuditableEntity : BaseDatedEntity
{
    public User? EntryBy { get; private set; }
    public User? UpdatedBy { get; private set; }
    public DateTime EntryDate { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; private set; } = DateTime.UtcNow;
    public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.Saved;

    public void SetEntry(User? entryBy)
    {
        EntryBy = entryBy;
        UpdatedDate = DateTime.UtcNow;
    }

    public void SetUpdate(User? updatedBy)
    {
        UpdatedBy = updatedBy;
        UpdatedDate = DateTime.UtcNow;
    }

    public void Submit()
    {
        VerificationStatus = VerificationStatus.Submitted;
    }

    public void Approve()
    {
        VerificationStatus = VerificationStatus.Approved;
    }
    public void Reject()
    {
        VerificationStatus = VerificationStatus.Rejected;
    }

    public bool IsTerminated => ToDate != null;
    public bool IsVerified => VerificationStatus == VerificationStatus.Approved;
    public bool IsRejected => VerificationStatus == VerificationStatus.Rejected;
    public bool IsUnapproved => VerificationStatus == VerificationStatus.Submitted;

    public bool ValidOnDate(DateTime date)
    {
        return ValidOnDate(DateOnly.FromDateTime(date));
    }

    public bool ValidOnDate(DateOnly date)
    {
        if (!IsVerified)
            return false;
        return date >= DateOnly.FromDateTime(EntryDate) && (ToDate == null || date <= ToDate);
    }
}
