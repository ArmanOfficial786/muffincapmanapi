using Security.Domain.Entities.BaseEntities;

namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonOccupation : BaseDatedEntity
{
    public int SeqNo { get; set; }

    public decimal AnnualIncome { get; set; }
    public virtual OccupationType? Occupation { get; set; }


    public BasePersonOccupation(int seqNo,
        decimal annualIncome,
        DateOnly? fromDate,
        DateOnly? toDate,
        OccupationType? occupation)
    {
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        Occupation = occupation;
    }

    protected BasePersonOccupation() { }

    public void UpdatePersonOccupation(int seqNo,
        decimal annualIncome, 
        OccupationType? occupation)
    {
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        Occupation = occupation;
    }
}
