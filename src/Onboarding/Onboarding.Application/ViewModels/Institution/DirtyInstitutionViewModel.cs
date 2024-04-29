namespace Onboarding.Application.ViewModels.Institution;
public record DirtyInstitutionViewModel
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Boid { get; init; }
    public string TelNo { get; init; }
    public string Pan { get; init; }
    public List<DirtyInstitutionAddressViewModel> institutionAddresses { get; init; }=new List<DirtyInstitutionAddressViewModel>();
    public List<DirtyInstitutionContactViewModel> InstitutionContacts { get; init; }=new List<DirtyInstitutionContactViewModel>(); 
    public List<DirtyInstitutionContactPersonViewModel> InstitutionContactPersons { get; init; }=new List<DirtyInstitutionContactPersonViewModel>(); 
    public List<DirtyInstitutionContactViewModel> InstitutionDocuments { get; init; }=new List<DirtyInstitutionContactViewModel>(); 

    public DirtyInstitutionViewModel(Guid id, string name, string boid, string telNo, string pan)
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
            CreateMap<DirtyInstitution, DirtyInstitutionViewModel>();
        }
    }

}
