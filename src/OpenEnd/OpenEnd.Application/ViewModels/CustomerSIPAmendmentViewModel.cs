namespace OpenEnd.Application.ViewModels;
public class CustomerSIPAmendmentViewModel
{
    public DateOnly? EndDate { get; set; }
    public SIPType SIPType { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
    public SIPPaymentType? PaymentType { get; set; }
}
