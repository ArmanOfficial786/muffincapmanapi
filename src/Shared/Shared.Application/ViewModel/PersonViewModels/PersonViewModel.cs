namespace Shared.Application.ViewModel.PersonViewModels;
public record PersonViewModel
{ 
    public string FirstName { get; init; } 
    public string MiddleName { get; init; } 
    public string LastName { get; init; }
    public Gender Gender { get; init; }
    public DateOnly Dob { get; init; }
    public string Photo { get; init; } 
    public string Boid { get; init; }

    public List<PersonAddressViewModel> Addresses { get; init; }=new List<PersonAddressViewModel>();
    public List<PersonContactViewModel> ContactInfos { get; init; }=new List<PersonContactViewModel>();
    public List<PersonDocumentViewModel> Documents { get; init; }=new List<PersonDocumentViewModel>();
    public List<PersonRelativeViewModel> Relatives { get; init; } = new List<PersonRelativeViewModel>();
    public List<PersonOccupationViewModel> Occupations { get; init; } = new List<PersonOccupationViewModel>();

    public PersonViewModel(string firstName,
        string middleName,
        string lastName,
        Gender gender,
        DateOnly dob,
        string photo,
        string boid)
    {
           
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
            CreateMap<DirtyPerson, PersonViewModel>();
        }
    }
}
