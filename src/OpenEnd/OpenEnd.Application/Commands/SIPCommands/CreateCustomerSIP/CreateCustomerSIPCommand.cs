using System.Text.Json.Serialization;
using OpenEnd.Domain.Enums.SIP;
namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;

public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModel>>
{
    public Guid SchemeId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal Amount { get; set; }
    public List<CustomerSIPParameterDTO> Parameters { get; set; } = [];
}

public class CustomerSIPParameterDTO
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SIPParameter SIPParameter { get; set; }
    public string Value { get; set; }

    public CustomerSIPParameterDTO(SIPParameter sipParameter, string value)
    {
        SIPParameter = sipParameter;
        Value = value;
    }
}
