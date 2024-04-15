using Shared.Domain.Entities.AddressEntities;

namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonContact
{
    public int PersonContactId { get; set; }

    public Guid PersonId { get; set; }

    public ContactType ContactType { get; set; }

    public string? ContactValue { get; set; }
    public Country Country { get; set; }


    public BasePersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country)
    {
        PersonContactId = personContactId;
        PersonId = personId;
        ContactType = contactType;
        ContactValue = contactValue;
        Country = country;
    }
    public BasePersonContact() { }
}
