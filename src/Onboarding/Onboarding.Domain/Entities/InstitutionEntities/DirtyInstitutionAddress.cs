using Common.Domain.Entities.AddressEntities;
using Common.Domain.Entities.InstitutionEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionAddress1 : InstitutionAddress
{
    public DirtyInstitutionAddress1(Guid institutionId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, DateOnly? fromDate, DateOnly? toDate, Country country, Municipality? muncipality, Province? province) : base(institutionId, addressTypeId, countryId, provinceId, stateName, city, muncipalityId, wardNo, addressLine1, addressLine2, fromDate, toDate, country, muncipality, province)
    {
    }
}
