namespace Common.Application.Queries.Common.ViewModels;
public class MunicipalityViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int ProvinceId { get; set; }
    public MunicipalityViewModel(int id, string name, int provinceId)
    {
        Id = id;
        Name = name;
        ProvinceId = provinceId;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Municipality, MunicipalityViewModel>();
        }
    }

}
