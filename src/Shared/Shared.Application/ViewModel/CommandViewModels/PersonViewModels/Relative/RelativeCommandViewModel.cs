namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels.Relative;
public class RelativeCommandViewModel
{
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string? Photo { get; set; }
    public string? Boid { get; set; }

    public List<RelativeAddressViewModel> Addresses { get; set; } = new List<RelativeAddressViewModel>();
    public List<RelativeContactViewModel> ContactInfos { get; set; } = new List<RelativeContactViewModel>();
    public List<RelativeDocumentViewModel> Documents { get; set; } = new List<RelativeDocumentViewModel>();
    public List<RelativeOccupationViewModel> Occupations { get; set; } = new List<RelativeOccupationViewModel>();

    public RelativeCommandViewModel(string firstName,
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
            CreateMap<DirtyPerson, PersonViewModel>();
        }
    }
}
