using System.ComponentModel.DataAnnotations.Schema;
using Shared.Domain.Entities;
using Shared.Domain.Enums;

namespace Common.Domain.Entities;

public abstract class AuditableEntity : BaseEntity
{
    [ForeignKey("EntryBy")]
    public Guid EntryById { get; set; }
    // public User EntryBy { get; set; }s
    public DateTime EntryDate { get; set; } = DateTime.Now;
    //[ForeignKey("UpdatedBy")]
    public Guid? UpdatedById { get; set; }
    // public User? UpdatedBy { get; set; }f
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
    public DateTime? ToDate { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
}
