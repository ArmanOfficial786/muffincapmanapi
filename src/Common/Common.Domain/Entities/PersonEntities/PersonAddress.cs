namespace Common.Domain.Entities.PersonEntities;

public class PersonAddress : BaseAddress
{
    public PersonAddress(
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

    public PersonAddress(
       AddressType addressType,
       int countryId,
       int? provinceId,
       string? stateName,
       string? city,
       int? municipalityId,
       int? wardNo,
       string addressLine1,
       string? addressLine2
   )
    {
        AddressType = addressType;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MunicipalityId = municipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

#pragma warning disable CS8618
    private PersonAddress() { }
}
