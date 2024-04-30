namespace Shared.Application.ViewModel.InstitutionViewModels;
public class InstitutionContactViewModel
{
    public Guid ContactId { get; init; }
    public int SeqNo { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; init; } 
    public string? ContactValue { get; init; }
    public int CountryId { get; init; }
    public InstitutionContactViewModel(Guid contactId, int seqNo, ContactType contactType, string? contactValue, int countryId)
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
            CreateMap<DirtyInstitutionContact, InstitutionContactViewModel>();
        }
    }
}
