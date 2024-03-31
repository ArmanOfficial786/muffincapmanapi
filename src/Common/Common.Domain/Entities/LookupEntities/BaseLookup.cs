using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Enums;

namespace Common.Domain.Entities.LookupEntities;

public abstract class BaseLookup
{
    public int Id { get; set; }

    public string? NameEng { get; set; }

    public string? NameAlt { get; set; }

    public Status Status { get; set; } 

    public virtual ICollection<InstitutionDocument> InstitutionDocument { get; set; } = new List<InstitutionDocument>();      
}
