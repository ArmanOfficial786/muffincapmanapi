using AutoMapper;
using OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP;
 

namespace OpenEnd.Application.ViewModals;
public class CustomerSIPViewModal
{    
    public Guid Id { get; set; }
    //public string RegistrationNumber { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public SIPType SIPType { get; set; }
    

    public List<CustomerSIPParameterViewModel> CustomerSIPParameter { get; set; } = new List<CustomerSIPParameterViewModel>();
    public class Mapping : Profile
    {
     
        public Mapping()
        {
            CreateMap<CustomerSIP, CustomerSIPViewModal>();
            //        .ForMember(x => x.CustomerSIPParameter, opt => opt.MapFrom(src => src.CutomerSIPs));

            //CreateMap<CustomerSIPParameters, CustomerSIPParameterViewModel>()
            //    .ForMember(x => x.SIPParameter, opt => opt.MapFrom(src => src.SIPParameter))
            //    .ForMember(x => x.Value, opt => opt.MapFrom(src => src.Value));  

            CreateMap<CustomerSIPParameters, CustomerSIPParameterViewModel>()
               .ForMember(dest => dest.CustomerSIPId, opt => opt.MapFrom(src => src.CustomerSIPId));
        }


    }
}
