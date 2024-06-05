namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public record CreatePersonContactCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<PersonContactModel> Contacts { get; set; } = new();
    public CreatePersonContactCommand(long submissionNo, List<PersonContactModel> contacts)
    {
        SubmissionNo = submissionNo;
        Contacts = contacts;

    }
}


public class PersonContactModel
{
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public string CountryCode { get; set; }

    public PersonContactModel(int seqNo, ContactType contactType, string? contactValue, string countryCode)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }
}
