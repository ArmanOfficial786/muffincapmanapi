namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonAddress : BaseAddress
{
    public DirtyPersonAddress(
        AddressType addressType,
        Country country,
        int? provinceId,
        string? stateName,
        string? city,
        int? districtId,
        int? municipalityId,
        int? wardId,
        string addressLine1,
        string? addressLine2
    )
        : base(
            addressType,
            country,
            provinceId,
            stateName,
            city,
            districtId,
            municipalityId,
            wardId,
            addressLine1,
            addressLine2
        ) { }

    public DirtyPersonAddress(
        AddressType addressType,
        Country country,
        Province? province,
        string? stateName,
        string? city,
        District? district,
        Municipality? municipality,
        Ward? ward,
        string addressLine1,
        string? addressLine2
    )
        : base(
            addressType,
            country,
            province,
            stateName,
            city,
            district,
            municipality,
            ward,
            addressLine1,
            addressLine2
        ) { }

#pragma warning disable CS8618
    private DirtyPersonAddress() { }

    public void updatePersonAddress(
        AddressType addressType,
        Country country,
        Province? province,
        string? stateName,
        string? city,
        District? district,
        Municipality? municipality,
        Ward? ward,
        string addressLine1,
        string? addressLine2
    )
    {
        AddressType = addressType;
        Country = country;
        Province = province;
        StateName = stateName;
        City = city;
        District = district;
        Municipality = municipality;
        Ward = ward;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }
}
