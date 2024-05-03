namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record RelativePersonViewModel
{

    public string FirstName { get; init; }
    public string MiddleName { get; init; }
    public string LastName { get; init; }
    public Gender Gender { get; init; }
    public DateOnly Dob { get; init; }
    public string Photo { get; init; } 

    public List<AddressQueryViewModel> Addresses { get; init; } = new List<AddressQueryViewModel>();
    public List<ContactQueryViewModel> ContactInfos { get; init; } = new List<ContactQueryViewModel>();
    public List<PersonDocumentViewModel> Documents { get; init; } = new List<PersonDocumentViewModel>(); 
    public List<PersonOccupationViewModel> Occupations { get; init; } = new List<PersonOccupationViewModel>();

    public RelativePersonViewModel(string firstName,
        string middleName,
        string lastName,
        Gender gender,
        DateOnly dob,
        string photo)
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
            CreateMap<DirtyPerson, RelativePersonViewModel>();
        }
    }
}
