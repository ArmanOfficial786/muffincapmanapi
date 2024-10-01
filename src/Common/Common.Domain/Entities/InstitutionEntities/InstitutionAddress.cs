namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionAddress : BaseAddress
{
    public InstitutionAddress(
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
    private InstitutionAddress() { }
}
