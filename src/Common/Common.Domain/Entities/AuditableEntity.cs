using System.ComponentModel.DataAnnotations.Schema;
using Common.Domain.Enums;

namespace Common.Domain.Entities;

public class AuditableEntity
{
    public Guid Id { get; set; }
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
