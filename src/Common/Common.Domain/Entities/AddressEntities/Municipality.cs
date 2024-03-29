namespace Common.Domain.Entities.AddressEntities;

public class Municipality
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ProvinceId { get; set; }

    public virtual Province Province { get; set; } = null!;
}
