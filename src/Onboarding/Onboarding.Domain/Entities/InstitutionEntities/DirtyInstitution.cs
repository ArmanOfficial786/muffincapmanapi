using Common.Domain.Entities.AddressEntities;
using Common.Domain.Entities.InstitutionEntities;
using Shared.Domain.Entities.AddressEntities;
using Shared.Domain.Entities.InstitutionEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitution : Institution
{
    public DirtyInstitution(int id, string first, string boid, string? telno, string? pan, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, string? contactPerson, string contactPersonNumber, Country country, Municipality? muncipality, Province? province) : base(id, first, boid, telno, pan, countryId, provinceId, stateName, city, muncipalityId, wardNo, addressLine1, addressLine2, contactPerson, contactPersonNumber, country, muncipality, province)
    {
    }
}
