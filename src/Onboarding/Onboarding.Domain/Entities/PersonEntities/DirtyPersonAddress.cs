namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonAddress : BasePersonAddress
{
    public DirtyPersonAddress(
        DirtyPerson person,
        AddressType addressType,
        Country country,
        Province? province,
        string? stateName,
        string? city,
        Municipality? municipality,
        int? wardNo,
        string addressLine1,
        string? addressLine2
    )
    : base(addressType, country, province, stateName, city, municipality, wardNo, addressLine1, addressLine2)
    {
    }

#pragma warning disable CS8618
    private DirtyPersonAddress() { }
}
