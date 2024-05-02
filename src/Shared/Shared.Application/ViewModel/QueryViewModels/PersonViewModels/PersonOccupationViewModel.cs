namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record PersonOccupationViewModel
{
    public Guid Id { get; init; }
    public int SeqNo { get; init; }
    public decimal AnnualIncome { get; init; }
    public Guid OccupationTypeId { get; init; }

    public PersonOccupationViewModel(Guid id, int seqNo, decimal annualIncome, Guid occupationTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyPersonOccupation, PersonDocumentViewModel>();
        }
    }
}
