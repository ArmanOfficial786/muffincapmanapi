using Common.Domain.Entities.AddressEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class Institution
{
    public Institution(int id, string first, string boid, string? telno, string? pan, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, string? contactPerson, string contactPersonNumber, Country country, Municipality? muncipality, Province? province)
    {
        Id = id;
        First = first;
        Boid = boid;
        Telno = telno;
        Pan = pan;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MuncipalityId = muncipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
        ContactPerson = contactPerson;
        ContactPersonNumber = contactPersonNumber;
        Country = country;
        Muncipality = muncipality;
        Province = province;
    }

    public int Id { get; set; }

    public string First { get; set; }
    public string First { get; set; }  

    public string Boid { get; set; }
    public string Boid { get; set; } 

    public string? Telno { get; set; }

    public string? Pan { get; set; }

    public int CountryId { get; set; }

    public int? ProvinceId { get; set; }

    public string? StateName { get; set; }

    public string? City { get; set; }

    public int? MuncipalityId { get; set; }

    public int? WardNo { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? ContactPerson { get; set; }

    public string ContactPersonNumber { get; set; }
    public string ContactPersonNumber { get; set; }  

    public virtual Country Country { get; set; }

    public virtual Country Country { get; set; } 
    public virtual Municipality? Muncipality { get; set; }

    public virtual Province? Province { get; set; }

    public Institution(int id, string first, string boid, string? telno, string? pan, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, string? contactPerson, string contactPersonNumber, Country country, Municipality? muncipality, Province? province)
    {
        Id = id;
        First = first;
        Boid = boid;
        Telno = telno;
        Pan = pan;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MuncipalityId = muncipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
        ContactPerson = contactPerson;
        ContactPersonNumber = contactPersonNumber;
        Country = country;
        Muncipality = muncipality;
        Province = province;
    }
}
