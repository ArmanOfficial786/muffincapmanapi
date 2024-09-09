namespace OpenEnd.Application.ViewModels;

public class SchemeCustomerViewModel
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public List<CustomerSIPViewModel> CustomerSIPs { get; set; } = [];
    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<SchemeCustomer, SchemeCustomerViewModel>();
        }
    }
}
