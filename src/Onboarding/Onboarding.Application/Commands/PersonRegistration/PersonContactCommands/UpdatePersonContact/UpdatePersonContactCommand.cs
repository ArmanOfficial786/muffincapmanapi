namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.UpdatePersonContact;
public record UpdatePersonContactCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<UpdatePersonContactModel> Contacts { get; set; } = new();
    public UpdatePersonContactCommand(long submissionNo)
    {
        SubmissionNo = submissionNo;
    }
}
public class UpdatePersonContactModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public string CountryCode { get; set; }

    public UpdatePersonContactModel(Guid? id, int seqNo, ContactType contactType, string? contactValue, string countryCode)
    {
        Id = id;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }
}
