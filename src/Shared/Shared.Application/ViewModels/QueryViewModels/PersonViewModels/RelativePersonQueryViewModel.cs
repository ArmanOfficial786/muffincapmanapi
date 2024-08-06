namespace Shared.Application.ViewModels.QueryViewModels.PersonViewModels;
public record RelativePersonQueryViewModel
{

    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    public Gender Gender { get; set; }
    public DateOnly Dob { get; set; }
    public string? Photo { get; set; }

    public List<AddressQueryViewModel> Addresses { get; set; } = [];
    public List<ContactQueryViewModel> ContactInfos { get; set; } = [];
    public List<PersonDocumentQueryViewModel> Documents { get; set; } = [];
    public List<PersonOccupationQueryViewModel> Occupations { get; set; } = [];

    public RelativePersonQueryViewModel(string firstName,
        string? middleName,
        string lastName,
        Gender gender,
        DateOnly dob,
        string? photo)
    {

        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Photo = photo;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPerson, RelativePersonQueryViewModel>();
            _ = CreateMap<Person, RelativePersonQueryViewModel>();

        }
    }
}
