using Common.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class PersonContactInfo :AuditableEntity
{
    public int PersonContactId { get; set; }

    public Guid PersonId { get; set; }

    public ContactType ContactType { get; set; }

    public string? ContactValue { get; set; }

    public int CountryId { get; set; }

    public PersonContactInfo(int personContactId, Guid personId, ContactType contactType, string? contactValue, int countryId)
    {
        PersonContactId = personContactId;
        PersonId = personId;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }
}
