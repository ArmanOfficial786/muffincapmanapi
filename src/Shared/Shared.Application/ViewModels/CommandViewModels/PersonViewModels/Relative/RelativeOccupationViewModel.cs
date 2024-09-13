namespace Shared.Application.ViewModels.CommandViewModels.PersonViewModels.Relative;
public class RelativeOccupationViewModel
{
    public Guid? Id { get; set; }
    public decimal AnnualIncome { get; set; }
    public Guid OccupationTypeId { get; set; }
    public RelativeOccupationViewModel(Guid? id, decimal annualIncome, Guid occupationTypeId)
    {
        Id = id;
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonOccupation, RelativeOccupationViewModel>();
        }
    }
}
