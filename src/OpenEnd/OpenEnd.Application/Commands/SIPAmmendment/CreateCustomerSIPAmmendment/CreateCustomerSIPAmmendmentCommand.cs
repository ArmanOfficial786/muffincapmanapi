namespace OpenEnd.Application.Commands.SIPAmmendment.CreateCustomerSIPAmmendment;
public class CreateCustomerSIPAmmendmentCommand : IRequest<Response<CustomerSIPAmmendmentViewModel>>
{
    public Guid CustomerSIPID { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPType SIPType { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
    public SIPPaymentType? PaymentType { get; set; }
}
