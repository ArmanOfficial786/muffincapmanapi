namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonOccupation
{
    public Guid PersonId { get; set; }

    public int SeqNo { get; set; }

    public int? OccupationTypeId { get; set; }

    public decimal AnnualIncome { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual OccupationType? Occupation { get; set; }


    public BasePersonOccupation(Guid personId, int seqNo, int? occupationTypeId, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation)
    {
        PersonId = personId;
        SeqNo = seqNo;
        OccupationTypeId = occupationTypeId;
        AnnualIncome = annualIncome;
        FromDate = fromDate;
        ToDate = toDate;
        Occupation = occupation;
    }

    public BasePersonOccupation() { }
}
