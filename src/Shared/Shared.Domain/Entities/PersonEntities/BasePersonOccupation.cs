namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonOccupation
{
    public Guid Id { get; set; }

    public int SeqNo { get; set; }

    public decimal AnnualIncome { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual OccupationType? Occupation { get; set; }


    public BasePersonOccupation(int seqNo,
        decimal annualIncome,
        DateOnly? fromDate,
        DateOnly? toDate, 
        OccupationType? occupation)
    {
        SeqNo = seqNo; 
        AnnualIncome = annualIncome;
        FromDate = fromDate;
        ToDate = toDate;
        Occupation = occupation;
    }

    protected BasePersonOccupation() { }
}
