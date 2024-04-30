namespace Shared.Application.ViewModel.InstitutionViewModels;
public record InstitutionViewModel
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Boid { get; init; }
    public string TelNo { get; init; }
    public string Pan { get; init; }
    public List<InstitutionAddressViewModel> institutionAddresses { get; init; }=new List<InstitutionAddressViewModel>();
    public List<InstitutionContactViewModel> InstitutionContacts { get; init; }=new List<InstitutionContactViewModel>(); 
    public List<InstitutionContactPersonViewModel> InstitutionContactPersons { get; init; }=new List<InstitutionContactPersonViewModel>(); 
    public List<InstitutionContactViewModel> InstitutionDocuments { get; init; }=new List<InstitutionContactViewModel>(); 

    public InstitutionViewModel(Guid id, string name, string boid, string telNo, string pan)
    {
        Id = id;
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
