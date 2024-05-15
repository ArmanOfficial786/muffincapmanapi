namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels.Relative;
public class RelativeContactViewModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public int CountryId { get; set; }
    public RelativeContactViewModel(Guid? id, int seqNo, ContactType contactType, string? contactValue, int countryId)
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
            CreateMap<DirtyPersonContact, ContactViewModel>();
        }
    }

}
