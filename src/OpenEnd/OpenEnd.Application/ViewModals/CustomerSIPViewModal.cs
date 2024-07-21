using AutoMapper;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP;
using OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
using MutualFund.Domain.Entities.SchemeEntities;
using OpenEnd.Domain.Entities.CustomerEntites;
using static OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP.CreateCustomerSIPCommand;

namespace OpenEnd.Application.ViewModals;

    public class CustomerSIPViewModal
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public List<CustomerSIPViewModel> CustomerSIPs { get; set; } = new();
    }

    public class CustomerSIPViewModel
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public SIPType SIPType { get; set; }
        public List<CustomerSIPParametersViewModel> Parameters { get; set; } = new();
    }

    public class CustomerSIPParametersViewModel
    {
        public Guid SIPParameterId { get; set; }
        public SIPParameter SIPParameter { get; set; } // Enum value
        public string? Value { get; set; }
    }

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CustomerSIPDto, CustomerSIP>();
            CreateMap<CustomerSIPParameterDto, CustomerSIPParameters>();
            CreateMap<SchemeCustomer, CustomerSIPViewModal>();

        }
    }


