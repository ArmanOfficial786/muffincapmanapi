namespace Common.Domain.Entities.PersonEntities;

public class PersonContactInfo : BasePersonContact
{
    public PersonContactInfo(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country)
    : base(personContactId, personId, contactType, contactValue, country.Id)
    {
    }

#pragma warning disable CS8618
    private PersonContactInfo() { }
}
