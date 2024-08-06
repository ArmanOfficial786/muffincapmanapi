namespace Shared.Application.ViewModels.CommandViewModels.InstitutionViewModels;
public class InstitutionContactPersonViewModel
{
    public Guid PersonId { get; set; }
    public Guid InstitutionDesignationId { get; set; }
    public InstitutionContactPersonViewModel(Guid personId, Guid institutionDesignationId)
    {
        PersonId = personId;
        InstitutionDesignationId = institutionDesignationId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyInstitutionContactPerson, InstitutionContactPersonViewModel>();
        }
    }
}
