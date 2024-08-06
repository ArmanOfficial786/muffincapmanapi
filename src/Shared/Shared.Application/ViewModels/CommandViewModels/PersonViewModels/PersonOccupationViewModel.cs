namespace Shared.Application.ViewModels.CommandViewModels.PersonViewModels;
public record PersonOccupationViewModel
{

    public decimal AnnualIncome { get; set; }
    public Guid OccupationTypeId { get; set; }
    public PersonOccupationViewModel(decimal annualIncome, Guid occupationTypeId)
    {
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonOccupation, PersonOccupationViewModel>();
        }
    }
}
