using System.Text.Json.Serialization;
using OpenEnd.Domain.Entities.CustomerEntites;
using OpenEnd.Domain.Entities.SIPEntities;
using OpenEnd.Domain.Enums.SIP;

namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModal>>
{
    public Guid SchemeCustomerId { get; set; }   
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SIPType SIPType { get; set; }

  
    public List<CreateCustomerSIPParameter> Parameters { get; set; } = new();
    
    public CreateCustomerSIPCommand(Guid schemeCustomerId, DateOnly startDate, DateOnly endDate, SIPType sIPType, List<CreateCustomerSIPParameter> parameters)
    {
        SchemeCustomerId = schemeCustomerId;
        StartDate = startDate;
        EndDate = endDate;
        SIPType= sIPType;
        Parameters = parameters;

    }
    public class CreateCustomerSIPParameter
    {
     //  public Guid CustomerSIPId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public SIPParameter SIPParameter { get; set; }
        public string Value { get; set; }
         
        public CreateCustomerSIPParameter(/*Guid customerSIPId,*/
            SIPParameter sIPParameter, string value)
        {
            //CustomerSIPId = customerSIPId;
            SIPParameter = sIPParameter;
            Value = value;
        }


    }

}
