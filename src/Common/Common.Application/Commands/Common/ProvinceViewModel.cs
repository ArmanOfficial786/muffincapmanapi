namespace Common.Application.Commands.Common;
public class ProvinceViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CountryId { get; set; }

    public ProvinceViewModel(int id, string name, int countryId)
    {
        Id = id;
        Name = name;
        CountryId = countryId;
    }

    private class Mapping:Profile

    {
        public Mapping()
        {
            CreateMap<Province, ProvinceViewModel>();
        }
    }
}
