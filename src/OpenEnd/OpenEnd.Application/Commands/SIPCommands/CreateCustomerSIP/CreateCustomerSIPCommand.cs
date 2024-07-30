using System.Text.Json.Serialization;
using OpenEnd.Domain.Enums.SIP;
namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;

public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModal>>
{
    public Guid SchemeId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SIPType SIPType { get; set; }
    public List<CustomerSIPParameterDTO> Parameters { get; set; } = new List<CustomerSIPParameterDTO>();
}

public class CustomerSIPParameterDTO
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SIPParameter SIPParameter { get; set; }
    public string Value { get; set; }

    public CustomerSIPParameterDTO(SIPParameter sIPParameter, string value)
    {
        SIPParameter = sIPParameter;
        Value = value;
    }
}
