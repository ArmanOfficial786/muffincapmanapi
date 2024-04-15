using Shared.Domain.Entities.CommonEntities;

namespace Common.Domain.Entities.PersonEntities;

public class PersonContact : BaseContact
{ 

    public PersonContact(int seqNo, ContactType contactType, string? contactValue, Country country)
   : base(seqNo, contactType, contactValue, country)
    {
    }

#pragma warning disable CS8618
    private PersonContact() { }
}
