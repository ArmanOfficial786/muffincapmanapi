namespace OpenEnd.Application.ViewModels;
public class CustomerSIPParameterViewModel
{
    public Guid Id { get; set; }
    public SIPParameter SIPParameter { get; set; }
    public string Value { get; set; }
    public CustomerSIPParameterViewModel(SIPParameter sipParameter, string value)
    {
        SIPParameter = sipParameter;
        Value = value;
    }
    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<CustomerSIPParameter, CustomerSIPParameterViewModel>();
        }
    }
}
