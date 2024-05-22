namespace MutualFund.Application.ViewModals.MutualScheme;
public class SchemeParameterViewModel
{
    public string? ParameterName { get; private set; }
    public string? ParameterValue { get; private set; }
    public SchemeParameterViewModel() { }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<SchemeParameter, SchemeParameterViewModel>();
        }
    }
}
