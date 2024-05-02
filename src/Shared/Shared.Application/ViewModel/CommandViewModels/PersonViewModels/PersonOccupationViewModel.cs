namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
public record PersonOccupationViewModel
{

    public decimal AnnualIncome { get; init; }
    public Guid OccupationTypeId { get; init; }
    public PersonOccupationViewModel( decimal annualIncome, Guid occupationTypeId)
    { 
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
