namespace OpenEnd.Application.Commands.SIPAmendment.CreateCustomerSIPAmendment;
public class CreateCustomerSIPAmendmentCommand : IRequest<Response<CustomerSIPAmendmentViewModel>>
{
    public Guid SipId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
}
