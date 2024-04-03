using Common.Domain.Entities.AddressEntities;
using Common.Domain.Entities.InstitutionEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionContactInfo : InstitutionContactInfo
{
    public DirtyInstitutionContactInfo(Guid institutionId, int seqNo, ContactType contactType, string? contactValue, int countryId, Country country) : base(institutionId, seqNo, contactType, contactValue, countryId, country)
    {
    }
}
