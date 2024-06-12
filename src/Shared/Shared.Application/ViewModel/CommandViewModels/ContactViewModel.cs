namespace Shared.Application.ViewModel.CommandViewModels;
public record ContactViewModel
{
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public string? CountryCode { get; set; }
    public ContactViewModel(int seqNo, ContactType contactType, string? contactValue, string? countryCode)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionContact, ContactViewModel>();
            CreateMap<DirtyPersonContact, ContactViewModel>();
            CreateMap<ContactViewModel, DirtyPersonContact>();
        }
    }
}
