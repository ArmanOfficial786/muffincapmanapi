namespace Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;
public class InstitutionContactPersonViewModel
{ 
    public Guid PersonId { get; init; }
    public Guid InstitutionDesignationId { get; init; }
    public InstitutionContactPersonViewModel( Guid personId, Guid institutionDesignationId)
    { 
        PersonId = personId;
        InstitutionDesignationId = institutionDesignationId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionContactPerson, InstitutionContactPersonViewModel>();
        }
    }
}
