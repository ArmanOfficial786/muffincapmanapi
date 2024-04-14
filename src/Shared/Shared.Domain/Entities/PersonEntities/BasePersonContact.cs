namespace Shared.Domain.Entities.PersonEntities;

public class BasePersonContact
{
    public int PersonContactId { get; set; }

    public Guid PersonId { get; set; }

    public ContactType ContactType { get; set; }

    public string? ContactValue { get; set; }
    public int CountryId { get; set; }


    public BasePersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, int countryId)
    {
        PersonContactId = personContactId;
        PersonId = personId;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }
}
