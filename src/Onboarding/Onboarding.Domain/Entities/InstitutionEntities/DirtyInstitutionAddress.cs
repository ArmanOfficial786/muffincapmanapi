namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionAddress : BaseAddress
{
    public DirtyInstitutionAddress(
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
    private DirtyInstitutionAddress() { }

    public void updateInstitutionAddress(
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
