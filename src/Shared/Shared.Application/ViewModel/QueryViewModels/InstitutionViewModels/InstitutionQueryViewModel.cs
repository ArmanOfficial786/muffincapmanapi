namespace Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
public record InstitutionQueryViewModel
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Boid { get; init; }
    public string TelNo { get; init; }
    public string Pan { get; init; }
    public List<AddressQueryViewModel> institutionAddresses { get; init; } = new List<AddressQueryViewModel>();
    public List<ContactQueryViewModel> InstitutionContacts { get; init; } = new List<ContactQueryViewModel>();
    public List<InstitutionContactPersonViewModel> InstitutionContactPersons { get; init; } = new List<InstitutionContactPersonViewModel>();
    public List<InstitutionDocumentQueryViewModel> InstitutionDocuments { get; init; } = new List<InstitutionDocumentQueryViewModel>();

    public InstitutionQueryViewModel(Guid id, string name, string boid, string telNo, string pan)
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
            CreateMap<DirtyInstitution, InstitutionQueryViewModel>();
        }
    }

}
