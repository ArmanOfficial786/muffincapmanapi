namespace Common.Application.ViewModels;

public class DistrictViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int ProvinceId { get; set; }

    public DistrictViewModel(int id, string name, int provinceId)
    {
        Id = id;
        Name = name;
        ProvinceId = provinceId;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<District, DistrictViewModel>();
        }
    }
}
