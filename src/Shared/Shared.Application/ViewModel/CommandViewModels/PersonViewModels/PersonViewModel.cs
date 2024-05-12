namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
public record PersonViewModel
{
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Gender Gender { get; set; }
    public DateOnly Dob { get; set; }
    public string Photo { get; set; }
    public string Boid { get; set; }

    public List<AddressViewModel> Addresses { get; set; } = new List<AddressViewModel>();
    public List<ContactViewModel> ContactInfos { get; set; } = new List<ContactViewModel>();
    public List<PersonDocumentViewModel> Documents { get; set; } = new List<PersonDocumentViewModel>();
    public List<RelativePersonViewModel> Relatives { get; set; } = new List<RelativePersonViewModel>();
    public List<PersonOccupationViewModel> Occupations { get; set; } = new List<PersonOccupationViewModel>();

    public PersonViewModel(string firstName,
        string middleName,
        string lastName,
        //Gender gender,
        //DateOnly dob,
        string photo,
        string boid)
    {

        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        // Gender = gender;
        // Dob = dob;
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
