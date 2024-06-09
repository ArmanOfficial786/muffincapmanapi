namespace Shared.Domain.Entities.CommonEntities;

public class Municipality
{
    public int Id { get; set; }
    [MaxLength(250)]
    public string Name { get; set; }
    public int ProvinceId { get; set; }
    public Municipality(int id, string name, int provinceId)
    {
        Id = id;
        Name = name;
        ProvinceId = provinceId;
    }
#pragma warning disable CS8618
    private Municipality() { }
}
