namespace Shared.Domain.Entities.PersonEntities;

public class BasePersonContactInfo
{
    public int PersonContactId { get; set; }

    public Guid PersonId { get; set; }

    public ContactType ContactType { get; set; }

    public string? ContactValue { get; set; }


    public BasePersonContactInfo(int personContactId, Guid personId, ContactType contactType, string? contactValue)
    {
        PersonContactId = personContactId;
        PersonId = personId;
        ContactType = contactType;
        ContactValue = contactValue;
    }
}
