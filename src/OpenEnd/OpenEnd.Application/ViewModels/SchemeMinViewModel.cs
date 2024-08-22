namespace OpenEnd.Application.ViewModels;
public class SchemeMinViewModel
{
    public Guid Id { get; set; }
    public string? SchemeNameEng { get; set; }
    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Scheme, SchemeMinViewModel>();
        }
    }
}
