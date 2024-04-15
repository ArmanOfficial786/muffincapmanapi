using Shared.Domain.Entities.AddressEntities;

namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonAddress
{
    public Guid PersonId { get; set; }

    public AddressType AddressType { get; set; }

    public int CountryId { get; set; }
    public Country Country { get; set; }

    public int? ProvinceId { get; set; }
    public Province? Province { get; set; }

    public string? StateName { get; set; }

    public string? City { get; set; }

    public int? MunicipalityId { get; set; }
    public Municipality? Municipality { get; set; }

    public int? WardNo { get; set; }

    public string AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

#pragma warning disable CS8618
    public BasePersonAddress() { }
    public BasePersonAddress(
        AddressType addressTypeId,
        Country country,
        Province? province,
        string? stateName,
        string? city,
        Municipality? municipality,
        int? wardNo,
        string addressLine1,
        string? addressLine2
    )
    {
        AddressTypeId = addressTypeId;
        Country = country;
        Province = province;
        StateName = stateName;
        City = city;
        Municipality = municipality;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }
}
