using Common.Domain.Entities.LookupEntities;

namespace Common.Domain.Entities.PersonEntities;

public class PersonOccupation
{
    public Guid PersonId { get; set; }

    public int SeqNo { get; set; }

    public int? OccupationTypeId { get; set; } 

    public decimal AnnualIncome { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual OccupationType? Occupation { get; set; }

    public virtual Person Person { get; set; } = null!;
}
