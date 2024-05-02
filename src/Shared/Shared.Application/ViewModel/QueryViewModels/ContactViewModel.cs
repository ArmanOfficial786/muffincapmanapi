namespace Shared.Application.ViewModel.QueryViewModels;
public record ContactViewModel
{
    public Guid Id { get; init; }
    public int SeqNo { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; init; }
    public string? ContactValue { get; init; }
    public int CountryId { get; init; }
    public ContactViewModel(Guid id, int seqNo, ContactType contactType, string? contactValue, int countryId)
    {
        Id = id;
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
        }
    }
}
