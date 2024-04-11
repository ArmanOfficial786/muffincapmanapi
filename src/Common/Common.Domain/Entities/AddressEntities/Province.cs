namespace Common.Domain.Entities.AddressEntities;

public class Province
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int CountryId { get; set; }

    public virtual Country Country { get; set; }
    public virtual ICollection<Municipality> Municipalities { get; set; }
    public Province(int id, string name, int countryId, Country country, ICollection<Municipality> municipalities)
    {
        Id = id;
        Name = name;
        CountryId = countryId;
        Country = country;
        Municipalities = municipalities;
    }
#pragma warning disable CS8618
    private Province() { }
}
