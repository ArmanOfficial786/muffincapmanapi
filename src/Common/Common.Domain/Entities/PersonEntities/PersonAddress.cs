using Common.Domain.Entities.AddressEntities;
using Common.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class PersonAddress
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

    public virtual Country Country { get; set; } = null!;

    public virtual Municipality? Muncipality { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual Province? Province { get; set; }
}
