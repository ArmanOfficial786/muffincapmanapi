namespace Common.Domain.Entities.PersonEntities;

public class PersonContactInfo: BasePersonContactInfo
{
   

    public Country Country { get; set; }

    public PersonContactInfo(int personContactId, Guid personId, ContactType contactType, string? contactValue, Country country)
    :base(personContactId,personId, contactType, contactValue)
    {
      
        Country = country;
    }
}
