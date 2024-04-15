namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonContact : BasePersonContact
{

    public DirtyPerson Person { get; set; }
    public DirtyPersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country, DirtyPerson person)
    : base(personContactId, personId, contactType, contactValue, country)
    {
        Country = country;
        Person = person;
    }
}
