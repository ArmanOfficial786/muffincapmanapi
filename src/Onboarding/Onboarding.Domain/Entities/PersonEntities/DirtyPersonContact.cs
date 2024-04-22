using Shared.Domain.Entities.CommonEntities;
using Shared.Domain.Enums;

namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonContact : BaseContact
{
    public DirtyPersonContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    : base(seqNo, contactType, contactValue, country)
    { 
    }

#pragma warning disable CS8618
    private DirtyPersonContact() { }
}
