namespace Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;
public record InstitutionViewModel
{ 
    public string Name { get; init; }
    public string Boid { get; init; }
    public string TelNo { get; init; }
    public string Pan { get; init; }
    //public List<AddressViewModel> institutionAddresses { get; init; } = new List<AddressViewModel>();
    //public List<ContactViewModel> InstitutionContacts { get; init; } = new List<ContactViewModel>();
    //public List<InstitutionContactPersonViewModel> InstitutionContactPersons { get; init; } = new List<InstitutionContactPersonViewModel>();
    //public List<InstitutionDocumentViewModel> InstitutionDocuments { get; init; } = new List<InstitutionDocumentViewModel>();

    public InstitutionViewModel( string name, string boid, string telNo, string pan)
    { 
        Name = name;
        Boid = boid;
        TelNo = telNo;
        Pan = pan;
    }

    public class Mapping : Profile
    {

        public Mapping()
        {
            CreateMap<DirtyInstitution, InstitutionViewModel>();
        }
    }

}
