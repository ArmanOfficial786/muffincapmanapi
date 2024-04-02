using System.Net.NetworkInformation;

namespace Common.Domain.Entities.AddressEntities;

public class Province:AuditableEntity
{
    public int ProvinceId { get; set; }

    public string Name { get; set; }  

    public int CountryId { get; set; }

    public virtual Country Country { get; set; }  

    private readonly List<Municipality> _Municipalities= new();
    public IReadOnlyCollection<Municipality> Municipality=> _Municipalities.AsReadOnly();
    public Province(int id, string name, int countryId, Country country )
    {
        ProvinceId = id;
        Name = name;
        CountryId = countryId;
        Country = country; 
    }

    public void AddMunicipality(Municipality municipality)
    {
        _Municipalities.Add(municipality);
    }
    public void RemoveMunicipality(Municipality municipality)
    {
        municipality.ToDate = DateTime.UtcNow; 
    }
}
