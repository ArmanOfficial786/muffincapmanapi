namespace MutualFund.Application.ViewModels.MutualScheme;
public class SchemeParameterViewModel
{
    public Guid Id { get; private set; }
    public string? ParameterName { get; private set; }
    public string? ParameterValue { get; private set; }
    public SchemeParameterViewModel() { }
    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<SchemeParameter, SchemeParameterViewModel>();
        }
    }
}
