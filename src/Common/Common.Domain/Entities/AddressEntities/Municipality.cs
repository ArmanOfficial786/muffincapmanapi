namespace Common.Domain.Entities.AddressEntities;

public class Municipality
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int ProvinceId { get; set; }

    public virtual Province Province { get; set; }

    public Municipality(int id, string name, int provinceId, Province province)
    {
        Id = id;
        Name = name;
        ProvinceId = provinceId;
        Province = province;
    }
#pragma warning disable CS8618
    private Municipality() { }
}
