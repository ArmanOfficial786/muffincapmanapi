namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonContact : BasePersonContact
{


    public Country Country { get; set; }

    public DirtyPersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country)
    : base(personContactId, personId, contactType, contactValue)
    {

        Country = country;
    }
}
