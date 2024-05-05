namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record PersonOccupationQueryViewModel
{
    public Guid Id { get; init; }
    public int SeqNo { get; init; }
    public decimal AnnualIncome { get; init; }
    public Guid OccupationTypeId { get; init; }

    public PersonOccupationQueryViewModel(Guid id, int seqNo, decimal annualIncome, Guid occupationTypeId)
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
            CreateMap<DirtyPersonOccupation, PersonDocumentQueryViewModel>();
        }
    }
}
