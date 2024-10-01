namespace Common.Application.ViewModels;

public class WardViewModel
{
    public int Id { get; set; }
    public int WardNo { get; set; }
    public int MunicipalityId { get; set; }

    public WardViewModel(int id, int wardNo, int municipalityId)
    {
        Id = id;
        WardNo = wardNo;
        MunicipalityId = municipalityId;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Ward, WardViewModel>();
        }
    }
}
