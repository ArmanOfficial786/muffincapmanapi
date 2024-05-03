namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommand:IRequest<Response<ContactQueryViewModel>>
{
    public int SeqNo { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; init; }
    public string ContactValue { get; init; }
    public int CountryId { get; init; }
    public CreatePersonContactCommand(int seqNo, ContactType contactType, string contactValue, int countryId)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }
}
