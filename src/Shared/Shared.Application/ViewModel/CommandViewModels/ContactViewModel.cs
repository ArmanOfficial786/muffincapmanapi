namespace Shared.Application.ViewModel.CommandViewModels;
public record ContactViewModel
{
    public int SeqNo { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; init; }
    public string? ContactValue { get; init; }
    public int CountryId { get; init; }
    public ContactViewModel( int seqNo, ContactType contactType, string? contactValue, int countryId)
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
