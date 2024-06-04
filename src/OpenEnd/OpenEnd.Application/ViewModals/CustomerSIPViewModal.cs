using AutoMapper;
using OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP; 

namespace OpenEnd.Application.ViewModals;
public class CustomerSIPViewModal
{    
    public Guid Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public SIPType SIPType { get; set; }
    public List<CustomerSIPParameterViewModel> CustomerSIPParameter { get; set; } = new List<CustomerSIPParameterViewModel>();
    public class Mapping : Profile
    {   
        public Mapping()
        {
            CreateMap<CustomerSIP, CustomerSIPViewModal>();
            CreateMap<CustomerSIPParameters, CustomerSIPParameterViewModel>()
            .ForMember(x => x.CustomerSIPId, opt => opt.MapFrom(src => src.CustomerSIPId));
        }
    }
}
