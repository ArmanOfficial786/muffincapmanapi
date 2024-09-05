namespace OpenEnd.Application.Commands.SIPAmendment.CreateCustomerSIPAmendment;
public class CreateCustomerSIPAmendmentCommand : IRequest<Response<CustomerSIPAmendmentViewModel>>
{
    public Guid CustomerSIPID { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPType SIPType { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
    public SIPPaymentType? PaymentType { get; set; }
}
