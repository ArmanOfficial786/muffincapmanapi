namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonContactInfo : BasePersonContactInfo
{


    public Country Country { get; set; }

    public DirtyPersonContactInfo(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country)
    : base(personContactId, personId, contactType, contactValue)
    {

        Country = country;
    }
}
