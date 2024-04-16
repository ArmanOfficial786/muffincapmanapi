namespace Shared.Domain.Entities.CommonEntities;

public class Country
{
    public int Id { get; set; }
    [MaxLength(10)]
    public string? Cd2 { get; set; }
    [MaxLength(10)]
    public string? Cd3 { get; set; }

    public string? DialCode { get; set; }
    [MaxLength(100)]

    public string CountryName { get; set; }
    private readonly List<Province> _provinces = new();
    [NotMapped]
    public IReadOnlyCollection<Province> Provinces => _provinces.AsReadOnly();

    public Country(int id, string? cd2, string? cd3, string? dialCode, string countryName)
    {
        Id = id;
        Cd2 = cd2;
        Cd3 = cd3;
        DialCode = dialCode;
        CountryName = countryName;
    }
}
