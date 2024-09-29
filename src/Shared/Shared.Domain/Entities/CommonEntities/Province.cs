namespace Shared.Domain.Entities.CommonEntities;

public class Province
{
    public int Id { get; set; }

    [MaxLength(250)]
    public string Name { get; set; }
    public int CountryId { get; set; }
    public ICollection<District> Districts { get; set; } = [];

    public Province(int id, string name, int countryId)
    {
        Id = id;
        Name = name;
        CountryId = countryId;
    }
#pragma warning disable CS8618
    private Province() { }
}
