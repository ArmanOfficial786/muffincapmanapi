using Common.Domain.Entities.AddressEntities;
using Common.Domain.Entities.InstitutionEntities;
using Shared.Domain.Entities.AddressEntities;
using Shared.Domain.Entities.Enums;
using Shared.Domain.Entities.InstitutionEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionContact : BaseInstitutionContact
{
    public DirtyInstitutionContact(Guid institutionId, int seqNo, ContactType contactType, string? contactValue, int countryId, Country country) : base(institutionId, seqNo, contactType, contactValue, countryId, country)
    {
    }
}
