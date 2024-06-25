namespace Shared.Application.ViewModel.QueryViewModels;
public record ContactQueryViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public int? CountryId { get; set; }
    public ContactQueryViewModel(Guid id, int seqNo, ContactType contactType, string? contactValue, int? countryId)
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
            CreateMap<DirtyPersonContact, ContactQueryViewModel>().ReverseMap();
            CreateMap<PersonContact, ContactQueryViewModel>().ReverseMap();
            CreateMap<DirtyInstitutionContact, ContactQueryViewModel>().ReverseMap();
            CreateMap<InstitutionContact, ContactQueryViewModel>().ReverseMap();

        }
    }
}
