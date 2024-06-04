using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Onboarding.Domain.Entities.InstitutionEntities;
using Onboarding.Domain.Entities.PersonEntities;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP;
using Shared.Application.ViewModel.QueryViewModels;

namespace OpenEnd.Application.ViewModals;
//public class CustomerSIPParameterViewModel
//{
//    public Guid Id { get; set; }
//    //public CustomerSIP CustomerSIP { get; private set; }
//    public SIPParameter SIPParameter { get; set; }
//    public string Value { get; set; }

//    public CustomerSIPParameterViewModel(SIPParameter parameterType, string value)
//    {        
//        SIPParameter = parameterType;
//        Value = value;
//    }
//#pragma warning disable CS8618
//    private CustomerSIPParameterViewModel() { }

//    public class Mapping : Profile
//    {
//        public Mapping()
//        {
//            CreateMap<CustomerSIPParameters, CustomerSIPParameterViewModel>();


//        }
//    }
//}
public class CustomerSIPParameterViewModel
{
    public Guid Id { get; set; }
    public SIPParameter SIPParameter { get; set; }
    public string Value { get; set; }
    public Guid CustomerSIPId { get; set; } 

    public CustomerSIPParameterViewModel(SIPParameter parameterType, string value)
    {
        SIPParameter = parameterType;
        Value = value;
    }

#pragma warning disable CS8618
    private CustomerSIPParameterViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<CustomerSIPParameters, CustomerSIPParameterViewModel>()
                .ForMember(x => x.CustomerSIPId, opt => opt.MapFrom(src => src.CustomerSIPId));
        }
    }
}
