namespace Common.Application.ViewModels;

public record KYCOccupationViewModel
{
    public Guid? Id { get; init; }
    public int SeqNo { get; init; }
    public decimal AnnualIncome { get; init; }
    public Guid OccupationTypeId { get; init; }

    public KYCOccupationViewModel(Guid? id, int seqNo, decimal annualIncome, Guid occupationTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }
}
