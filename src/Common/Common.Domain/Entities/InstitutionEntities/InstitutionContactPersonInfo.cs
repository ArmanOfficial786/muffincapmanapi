using Common.Domain.Entities.PersonEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContactPersonInfo
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public Guid? PersonId { get; set; } 

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual InstitutionDesignation? Designation { get; set; }

    public virtual Person? Person { get; set; }
}
