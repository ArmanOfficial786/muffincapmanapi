using Common.Domain.Entities.AddressEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class Institution
{
    public int Id { get; set; }

    public string First { get; set; } = null!;

    public string Boid { get; set; } = null!;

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

    public string ContactPersonNumber { get; set; } = null!;

    public virtual Country Country { get; set; } = null!;

    public virtual Municipality? Muncipality { get; set; }

    public virtual Province? Province { get; set; }
}
