namespace Common.Domain.Entities.PersonEntities;

public class PersonContact : BasePersonContact
{
    public PersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country)
    : base(personContactId, personId, contactType, contactValue, country)
    {
    }

#pragma warning disable CS8618
    private PersonContact() { }
}
