



using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPersonContactInfo : PersonContactInfo
{
    public DirtyPersonContactInfo(int personContactId, Guid personId, ContactType contactType, string? contactValue, int countryId) : base(personContactId, personId, contactType, contactValue, countryId)
    {
    }
}
