namespace Shared.Domain.Entities.CommonEntities;

public abstract class BaseAddress : BaseDatedEntity
{
    public AddressType AddressType { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; }
    public int? ProvinceId { get; set; }
    public Province? Province { get; set; }

    public int? DistrictId { get; set; }
    public District? District { get; set; }

    [MaxLength(50)]
    public string? StateName { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }
    public int? MunicipalityId { get; set; }
    public Municipality? Municipality { get; set; }
    public int? WardId { get; set; }
    public Ward? Ward { get; set; }

    [MaxLength(250)]
    public string AddressLine1 { get; set; }

    [MaxLength(250)]
    public string? AddressLine2 { get; set; }

#pragma warning disable CS8618
    protected BaseAddress() { }

    public BaseAddress(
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
    {
        AddressType = addressType;
        Country = country;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        DistrictId = districtId;
        MunicipalityId = municipalityId;
        WardId = wardId;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

    public BaseAddress(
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
        Municipality = municipality;
        Ward = ward;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

    public void UpdateAddress(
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
    {
        AddressType = addressType;
        Country = country;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        DistrictId = districtId;
        MunicipalityId = municipalityId;
        WardId = wardId;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

    public void UpdateAddress(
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
