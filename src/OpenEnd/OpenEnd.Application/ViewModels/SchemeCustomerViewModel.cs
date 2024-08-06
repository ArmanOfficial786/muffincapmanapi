using AutoMapper;
using OpenEnd.Domain.Entities.CustomerEntites;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP;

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

public class CustomerSIPViewModel
{
    public Guid Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPType SIPType { get; set; }
    public List<CustomerSIPParameterViewModel> Parameters { get; set; } = [];
    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<CustomerSIP, CustomerSIPViewModel>();
        }
    }
}
