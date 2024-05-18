namespace Common.Application.Queries.Common.ViewModels;
public class CountryViewModel
{
    public int Id { get; set; }
    public string? Cd2 { get; set; }
    public string? Cd3 { get; set; }

    public string? DialCode { get; set; }

    public string? Name { get; set; }
    public CountryViewModel()
    {
        
    }
    public CountryViewModel(int id, string? cd2, string? cd3, string? dialCode, string name)
    {
        Id = id;
        Cd2 = cd2;
        Cd3 = cd3;
        DialCode = dialCode;
        Name = name;
    }
#pragma warning disable CS8618
    public CountryViewModel() { }
    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Country, CountryViewModel>();
        }
    }


}
