namespace Onboarding.Application.ViewModels.Institution;
public class DirtyInstitutionContactViewModel
{
    public Guid ContactId { get; init; }
    public int SeqNo { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; init; } 
    public string? ContactValue { get; init; }
    public int CountryId { get; init; }
    public DirtyInstitutionContactViewModel(Guid contactId, int seqNo, ContactType contactType, string? contactValue, int countryId)
    {
        ContactId = contactId;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionContact, DirtyInstitutionContactViewModel>();
        }
    }
}
