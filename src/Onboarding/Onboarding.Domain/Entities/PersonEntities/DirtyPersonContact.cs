using Shared.Domain.Entities.Enums;
using Shared.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPersonContact : BasePersonContactInfo
{

    public DirtyPersonContact(int personContactId, Guid personId, ContactType contactType, string? contactValue, int countryId) : base(personContactId, personId, contactType, contactValue)
    {
    }
}
