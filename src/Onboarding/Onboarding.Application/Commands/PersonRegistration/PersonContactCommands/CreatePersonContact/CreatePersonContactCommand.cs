using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommand:IRequest<Response<ContactQueryViewModel>>
{ 
    public int SubmissionNo { get; set; }
    public List<PersonContactModel> Contacts { get; set; }
    public CreatePersonContactCommand(int submissionNo,List<PersonContactModel> contacts)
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
    public string ContactValue { get; set; }
    public int CountryId { get; set; }

    public PersonContactModel(int seqNo, ContactType contactType, string contactValue, int countryId)
    { 
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }
}
