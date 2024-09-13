namespace Shared.Application.ViewModels.CommandViewModels.InstitutionViewModels;
public record InstitutionViewModel
{
    public string Name { get; set; }
    public string Boid { get; set; }
    public string TelNo { get; set; }
    public string Pan { get; set; }
    //public List<AddressViewModel> institutionAddresses { get; set; } = new List<AddressViewModel>();
    //public List<ContactViewModel> InstitutionContacts { get; set; } = new List<ContactViewModel>();
    //public List<InstitutionContactPersonViewModel> InstitutionContactPersons { get; set; } = new List<InstitutionContactPersonViewModel>();
    //public List<InstitutionDocumentViewModel> InstitutionDocuments { get; set; } = new List<InstitutionDocumentViewModel>();

    public InstitutionViewModel(string name, string boid, string telNo, string pan)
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
            _ = CreateMap<DirtyInstitution, InstitutionViewModel>();
        }
    }

}
