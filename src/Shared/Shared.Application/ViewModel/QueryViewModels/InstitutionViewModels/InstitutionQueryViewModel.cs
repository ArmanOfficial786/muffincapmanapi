namespace Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
public record InstitutionQueryViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Boid { get; set; }
    public string TelNo { get; set; }
    public string Pan { get; set; }
    public List<AddressQueryViewModel> institutionAddresses { get; set; } = new List<AddressQueryViewModel>();
    public List<ContactQueryViewModel> InstitutionContacts { get; set; } = new List<ContactQueryViewModel>();
    public List<InstitutionContactPersonViewModel> InstitutionContactPersons { get; set; } = new List<InstitutionContactPersonViewModel>();
    public List<InstitutionDocumentQueryViewModel> InstitutionDocuments { get; set; } = new List<InstitutionDocumentQueryViewModel>();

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
            CreateMap<DirtyInstitution, InstitutionQueryViewModel>()
                .ForMember(x => x.institutionAddresses, options => options.MapFrom(prop => prop.InstitutionAddresses.Where(p => p.ToDate == null)))
                .ForMember(x => x.InstitutionContacts, options => options.MapFrom(prop => prop.InstitutionContacts.Where(p => p.ToDate == null)))
                .ForMember(x => x.InstitutionDocuments, options => options.MapFrom(prop => prop.InstitutionDocuments.Where(p => p.ToDate == null)))
                .ForMember(x => x.InstitutionContactPersons, options => options.MapFrom(prop => prop.InstitutionContactPersons.Where(p => p.ToDate == null)))
                 ;
            CreateMap<Institution, InstitutionQueryViewModel>()
               .ForMember(x => x.institutionAddresses, options => options.MapFrom(prop => prop.InstitutionAddresses.Where(p => p.ToDate == null)))
               .ForMember(x => x.InstitutionContacts, options => options.MapFrom(prop => prop.InstitutionContacts.Where(p => p.ToDate == null)))
               .ForMember(x => x.InstitutionDocuments, options => options.MapFrom(prop => prop.InstitutionDocuments.Where(p => p.ToDate == null)))
               .ForMember(x => x.InstitutionContactPersons, options => options.MapFrom(prop => prop.InstitutionContactPersons.Where(p => p.ToDate == null)))
                ;
        }
    }

}
