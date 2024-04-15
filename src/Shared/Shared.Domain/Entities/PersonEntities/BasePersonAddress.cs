namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonAddress
{
    public Guid PersonId { get; set; }

    public AddressType AddressTypeId { get; set; }

    public int CountryId { get; set; }

    public int? ProvinceId { get; set; }

    public string? StateName { get; set; }

    public string? City { get; set; }

    public int? MuncipalityId { get; set; }

    public int? WardNo { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }


    public BasePersonAddress(Guid personId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2)
    {
        PersonId = personId;
        AddressTypeId = addressTypeId;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MuncipalityId = muncipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }
    public BasePersonAddress() { }
}
