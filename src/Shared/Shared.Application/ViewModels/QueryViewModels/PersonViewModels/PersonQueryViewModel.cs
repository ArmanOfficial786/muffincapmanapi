namespace Shared.Application.ViewModels.QueryViewModels.PersonViewModels;
public record PersonQueryViewModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string Photo { get; set; }
    public string Boid { get; set; }

    public List<AddressQueryViewModel> Addresses { get; set; } = [];
    public List<ContactQueryViewModel> Contacts { get; set; } = [];
    public List<PersonDocumentQueryViewModel> Documents { get; set; } = [];
    public List<RelativeQueryViewModel> Relatives { get; set; } = [];
    public List<PersonOccupationQueryViewModel> Occupations { get; set; } = [];

    public PersonQueryViewModel(Guid id,
        string firstName,
        string? middleName,
        string lastName,
        Gender gender,
        DateOnly? dob,
        string photo,
        string boid)
    {
        Id = id;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Photo = photo;
        Boid = boid;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPerson, PersonQueryViewModel>()
                .ForMember(x => x.Addresses, options => options.MapFrom(prop => prop.Addresses.Where(p => p.ToDate == null)))
                .ForMember(x => x.Contacts, options => options.MapFrom(prop => prop.Contacts.Where(p => p.ToDate == null)))
                .ForMember(x => x.Documents, options => options.MapFrom(prop => prop.Documents.Where(p => p.ToDate == null)))
                .ForMember(x => x.Occupations, options => options.MapFrom(prop => prop.Occupations.Where(p => p.ToDate == null)))
                ;

            _ = CreateMap<Person, PersonQueryViewModel>()
                .ForMember(x => x.Addresses, options => options.MapFrom(prop => prop.Addresses.Where(p => p.ToDate == null)))
                .ForMember(x => x.Contacts, options => options.MapFrom(prop => prop.ContactInfos.Where(p => p.ToDate == null)))
                .ForMember(x => x.Documents, options => options.MapFrom(prop => prop.Documents.Where(p => p.ToDate == null)))
                .ForMember(x => x.Occupations, options => options.MapFrom(prop => prop.Occupations.Where(p => p.ToDate == null)))
                ;

        }
    }
}
