namespace Common.Application.ViewModels;

public class MunicipalityViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int DistrictId { get; set; }

    public MunicipalityViewModel(int id, string name, int districtId)
    {
        Id = id;
        Name = name;
        DistrictId = districtId;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Municipality, MunicipalityViewModel>();
        }
    }
}
