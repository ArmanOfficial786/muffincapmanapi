using Common.Domain.Entities.AddressEntities;
using Common.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class PersonAddress:AuditableEntity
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

    public virtual Country Country { get; set; }  

    public virtual Municipality? Muncipality { get; set; }

    public virtual Person Person { get; set; } 

    public virtual Province? Province { get; set; }
    public PersonAddress(Guid personId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, Country country, Person person, Province? province, Municipality? muncipality)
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
        Country = country;
        Person = person;
        Province = province;
        Muncipality = muncipality;
    }
}
