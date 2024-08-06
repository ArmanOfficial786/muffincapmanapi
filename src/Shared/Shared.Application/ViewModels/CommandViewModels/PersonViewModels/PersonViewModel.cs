namespace Shared.Application.ViewModels.CommandViewModels.PersonViewModels;
public record PersonViewModel
{
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string? Photo { get; set; }
    public string? Boid { get; set; }

    public List<AddressViewModel>? Addresses { get; set; } = [];
    public List<ContactViewModel>? ContactInfos { get; set; } = [];
    public List<PersonDocumentViewModel>? Documents { get; set; } = [];
    public List<PersonOccupationViewModel>? Occupations { get; set; } = [];

    public PersonViewModel(string firstName,
        string? middleName,
        string lastName,
        Gender gender,
        DateOnly? dob,
        string? photo,
        string? boid)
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
            _ = CreateMap<DirtyPerson, PersonViewModel>();
        }
    }
}
