namespace Common.Application.ViewModel;
public record KYCOccupationViewModel
{
    public int SeqNo { get; init; }
    public decimal AnnualIncome { get; init; }
    public virtual OccupationType? Occupation { get; init; }
}
