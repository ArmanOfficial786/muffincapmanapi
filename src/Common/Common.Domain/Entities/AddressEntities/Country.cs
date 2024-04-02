using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Domain.Entities.AddressEntities;

public class Country
{
    public int Id { get; set; }

    public string? Cd2 { get; set; }

    public string? Cd3 { get; set; }

    public string? DialCode { get; set; }

    public string CountryName { get; set; }

    //public virtual ICollection<Province> Provinces { get; set; }j
    ////private readonly ICollection<Province> _province= new(); 
    //public virtual ICollection<Province> Provinces 


    private readonly List<Province> _province = new();

    [NotMapped]
    public IReadOnlyCollection<Province> Provinces => _province.AsReadOnly();


    public Country(int id, string? cd2, string? cd3, string? dialCode, string countryName)
    {
        Id = id;
        Cd2 = cd2;
        Cd3 = cd3;
        DialCode = dialCode;
        CountryName = countryName; 
    } 
    
    public void AddProvince(Province province)
    {
        _province.Add(province);
    }

    public void RemoveProvince(Province province)
    {
        province.ToDate = DateTime.UtcNow; 
    }
}
