namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonContact : BasePersonContact
{

    public DirtyPerson Person { get; set; }
    public Country Country { get; set; }

    public DirtyPersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country, DirtyPerson person)
    : base(personContactId, personId, contactType, contactValue, country.Id)
    {

        Country = country;
        Person = person;
    }
}
