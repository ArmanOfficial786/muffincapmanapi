namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record PersonQueryViewModel
{
    public Guid Id { get; set; }
    public string FirstName { get; init; }
    public string MiddleName { get; init; }
    public string LastName { get; init; }
    public Gender Gender { get; init; }
    public DateOnly Dob { get; init; }
    public string Photo { get; init; }
    public string Boid { get; init; }

    public List<AddressQueryViewModel> Addresses { get; init; } = new List<AddressQueryViewModel>();
    public List<ContactQueryViewModel> ContactInfos { get; init; } = new List<ContactQueryViewModel>();
    public List<PersonDocumentQueryViewModel> Documents { get; init; } = new List<PersonDocumentQueryViewModel>();
    public List<RelativeViewModel> Relatives { get; init; } = new List<RelativeViewModel>();
    public List<PersonOccupationQueryViewModel> Occupations { get; init; } = new List<PersonOccupationQueryViewModel>();

    public PersonQueryViewModel(Guid id,
        string firstName,
        string middleName,
        string lastName,
        Gender gender,
        DateOnly dob,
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
            CreateMap<DirtyPerson, PersonQueryViewModel>();
        }
    }
}
