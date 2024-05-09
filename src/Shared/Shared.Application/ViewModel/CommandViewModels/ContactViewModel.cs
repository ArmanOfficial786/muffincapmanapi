namespace Shared.Application.ViewModel.CommandViewModels;
public record ContactViewModel
{
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public int CountryId { get; set; }
    public ContactViewModel(int seqNo, ContactType contactType, string? contactValue, int countryId)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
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
