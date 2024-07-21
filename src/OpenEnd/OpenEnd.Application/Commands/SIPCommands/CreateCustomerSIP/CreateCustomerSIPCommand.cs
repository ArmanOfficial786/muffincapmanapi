////using System.Text.Json.Serialization;
////using OpenEnd.Domain.Entities.CustomerEntites;
////using OpenEnd.Domain.Entities.SIPEntities;
////using OpenEnd.Domain.Enums.SIP;
////using Security.Domain.Entities;

////namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
////public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModal>>
////{
////    public Guid CustomerId { get; set; }
////    public Guid SchemeId { get; set; }
////    public decimal TotalUnits { get; set; }
////    public bool IsDREP { get; set; }
////    public DateOnly StartDate { get; set; }
////    public DateOnly? EndDate { get; set; }
////    [JsonConverter(typeof(JsonStringEnumConverter))]
////    public SIPType SIPType { get; set; }
////    public List<CreateCustomerSIPParameter> Parameters { get; set; } = new();
////    //public CreateCustomerSIPCommand(Guid schemeId, Branch branch, Guid customerId,DateOnly startDate, DateOnly? endDate, SIPType sIPType, List<CreateCustomerSIPParameter> parameters)
////    //{
////    //    SchemeId = schemeId;
////    //    Branch = branch;
////    //    CustomerId = customerId;
////    //    StartDate = startDate;
////    //    EndDate = endDate;
////    //    SIPType= sIPType;
////    //    Parameters = parameters;
////    //}
////    public class CreateCustomerSIPParameter
////    {      
////        [JsonConverter(typeof(JsonStringEnumConverter))]
////        public SIPParameter SIPParameter { get; set; }
////        public string Value { get; set; }
////        public CreateCustomerSIPParameter(SIPParameter sIPParameter, string value)
////        {            
////            SIPParameter = sIPParameter;
////            Value = value;
////        }
////    }
////}
//using System.Text.Json.Serialization;
//using OpenEnd.Domain.Enums.SIP;

//namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;

//public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModal>>
//{
//    public Guid CustomerId { get; set; }
//    public Guid SchemeId { get; set; }         
//    public decimal TotalUnits { get; set; }
//    public bool IsDREP { get; set; }
//    public DateOnly StartDate { get; set; }
//    public DateOnly? EndDate { get; set; }

//    [JsonConverter(typeof(JsonStringEnumConverter))]
//    public SIPType SIPType { get; set; }

//    public List<CreateCustomerSIPParameter> Parameters { get; set; } = new();

//    public CreateCustomerSIPCommand(Guid customerId, Guid schemeId,decimal totalUnits, bool isDREP, DateOnly startDate, DateOnly? endDate, SIPType sIPType, List<CreateCustomerSIPParameter> parameters)
//    {
//        CustomerId = customerId;
//        SchemeId = schemeId;            
//        TotalUnits = totalUnits;
//        IsDREP = isDREP;
//        StartDate = startDate;
//        EndDate = endDate;
//        SIPType = sIPType;
//        Parameters = parameters;
//    }

//    public class CreateCustomerSIPParameter
//    {
//        [JsonConverter(typeof(JsonStringEnumConverter))]
//        public SIPParameter SIPParameter { get; set; }

//        public string Value { get; set; }

//        public CreateCustomerSIPParameter(SIPParameter sIPParameter, string value)
//        {
//            SIPParameter = sIPParameter;
//            Value = value;
//        }
//    }
//}
using System.Text.Json.Serialization;
using OpenEnd.Domain.Enums.SIP;
using OpenEnd.Domain.Entities.CustomerEntites;
using MediatR;
namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;

    public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModal>>
    {
        public Guid CustomerId { get; set; }
        public Guid SchemeId { get; set; }
        public decimal TotalUnits { get; set; }
        public bool IsDREP { get; set; }
        //public DateOnly StartDate { get; set; }
        //public DateOnly? EndDate { get; set; }

        //[JsonConverter(typeof(JsonStringEnumConverter))]
        //public SIPType SIPType { get; set; }
    public List<CustomerSIPDto> CustomerSIPs { get; set; } = new();
    public class CustomerSIPDto
    {
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public SIPType SIPType { get; set; }
        public List<CustomerSIPParameterDto> Parameters { get; set; } = new List<CustomerSIPParameterDto>();

    }


    //public CreateCustomerSIPCommand(Guid customerId, Guid schemeId, decimal totalUnits, bool isDREP, DateOnly startDate, DateOnly? endDate, SIPType sIPType, List<CreateCustomerSIPParameter> parameters)
    //{
    //    CustomerId = customerId;
    //    SchemeId = schemeId;
    //    TotalUnits = totalUnits;
    //    IsDREP = isDREP;
    //    StartDate = startDate;
    //    EndDate = endDate;
    //    SIPType = sIPType;
    //    Parameters = parameters;
    //}

    public class CustomerSIPParameterDto
    {
            [JsonConverter(typeof(JsonStringEnumConverter))]
            public SIPParameter SIPParameter { get; set; }
            public string Value { get; set; }

        public CustomerSIPParameterDto(SIPParameter sIPParameter, string value)
        {
            SIPParameter = sIPParameter;
            Value = value;
        }
    }
    }
