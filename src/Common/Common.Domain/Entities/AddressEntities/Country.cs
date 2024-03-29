namespace Common.Domain.Entities.AddressEntities;

public class Country
{
    public int Id { get; set; }

    public string? Cd2 { get; set; }

    public string? Cd3 { get; set; }

    public string? DialCode { get; set; }

    public string CountryName { get; set; } = null!;

    public virtual ICollection<Province> Provinces { get; set; } = new List<Province>();
}
