

using Common.Domain.Entities.AddressEntities;
using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPersonAddresses : PersonAddress
{
    public DirtyPersonAddresses(Guid personId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, Country country, Person person, Province? province, Municipality? muncipality) : base(personId, addressTypeId, countryId, provinceId, stateName, city, muncipalityId, wardNo, addressLine1, addressLine2, country, person, province, muncipality)
    {
    }
}
