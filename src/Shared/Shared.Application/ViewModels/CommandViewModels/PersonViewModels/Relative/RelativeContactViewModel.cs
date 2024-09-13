namespace Shared.Application.ViewModels.CommandViewModels.PersonViewModels.Relative;
public class RelativeContactViewModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public string? CountryCode { get; set; }
    public RelativeContactViewModel(Guid? id, int seqNo, ContactType contactType, string? contactValue, string? countryCode)
    {
        Id = id;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonContact, ContactViewModel>();
        }
    }

}
