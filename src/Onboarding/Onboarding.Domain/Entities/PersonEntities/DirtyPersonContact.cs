using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonContact : BaseContact
{

    public DirtyPerson Person { get; set; }

    
    public DirtyPersonContact(int seqNo, ContactType contactType, string? contactValue, Country country, DirtyPerson person)
    : base(seqNo, contactType, contactValue, country)
    { 
        Person = person;
    }

#pragma warning disable CS8618
    private DirtyPersonContact() { }
}
