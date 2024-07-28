using Common.Domain.Entities.PersonEntities;

namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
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

    public List<AddressQueryViewModel> Addresses { get; set; } = new List<AddressQueryViewModel>();
    public List<ContactQueryViewModel> Contacts { get; set; } = new List<ContactQueryViewModel>();
    public List<PersonDocumentQueryViewModel> Documents { get; set; } = new List<PersonDocumentQueryViewModel>();
    public List<RelativeQueryViewModel> Relatives { get; set; } = new List<RelativeQueryViewModel>();
    public List<PersonOccupationQueryViewModel> Occupations { get; set; } = new List<PersonOccupationQueryViewModel>();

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
            CreateMap<DirtyPerson, PersonQueryViewModel>()
                .ForMember(x => x.Addresses, options => options.MapFrom(prop => prop.Addresses.Where(p => p.ToDate == null)))
                .ForMember(x => x.Contacts, options => options.MapFrom(prop => prop.Contacts.Where(p => p.ToDate == null)))
                .ForMember(x => x.Documents, options => options.MapFrom(prop => prop.Documents.Where(p => p.ToDate == null)))
                .ForMember(x => x.Occupations, options => options.MapFrom(prop => prop.Occupations.Where(p => p.ToDate == null)))
                ;

            CreateMap<Person, PersonQueryViewModel>();

        }
    }
}
