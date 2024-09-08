using System.Text.Json.Serialization;
using OpenEnd.Domain.Enums.SIP;
namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;

public class CreateCustomerSIPCommand : IRequest<Response<CustomerSIPViewModel>>
{
    public Guid SchemeId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
    public SIPPaymentType PaymentType { get; set; }
    public string? ReturnURL { get; set; }
}
