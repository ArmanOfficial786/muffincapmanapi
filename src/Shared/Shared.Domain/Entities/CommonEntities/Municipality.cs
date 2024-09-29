namespace Shared.Domain.Entities.CommonEntities;

public class Municipality
{
    public int Id { get; set; }

    [MaxLength(250)]
    public string Name { get; set; }
    public int DistrictId { get; set; }
    public ICollection<Ward> Wards { get; set; } = [];

    public Municipality(int id, string name, int districtId)
    {
        Id = id;
        Name = name;
        DistrictId = districtId;
    }
#pragma warning disable CS8618
    private Municipality() { }
}
