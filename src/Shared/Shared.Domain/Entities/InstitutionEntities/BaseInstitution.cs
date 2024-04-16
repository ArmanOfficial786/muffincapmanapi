using System.ComponentModel.DataAnnotations;

namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitution : BaseEntity
{
    public string First { get; set; }
    [MaxLength(16)]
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

    public BaseInstitution(Guid id, string first, string boid, string? telno, string? pan, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, string? contactPerson, string contactPersonNumber)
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

    }
#pragma warning disable CS8618
    public BaseInstitution() { }
}
