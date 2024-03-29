namespace Common.Domain.Entities.AddressEntities;

public class Province
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int CountryId { get; set; }

    public virtual Country Country { get; set; } = null!;
    public virtual ICollection<Municipality> Municipalities { get; set; } = new List<Municipality>();
}
