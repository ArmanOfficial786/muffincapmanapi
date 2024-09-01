namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPAmendment : AuditableEntity
{
    public DateOnly? EndDate { get; private set; }
    public SIPType SIPType { get; private set; } = SIPType.Fixed;
    public SIPIntervalType IntervalType { get; private set; }
    public decimal Amount { get; private set; }
    public SIPPaymentType? PaymentType { get; private set; } // null means payment is done manually
    public CustomerSIPAmendment(
        DateOnly? endDate,
        SIPType sipType,
        SIPIntervalType intervalType,
        decimal amount,
        SIPPaymentType? paymentType
    )
    {
        EndDate = endDate;
        SIPType = sipType;
        IntervalType = intervalType;
        Amount = amount;
        PaymentType = paymentType;
    }

#pragma warning disable CS8618
    private CustomerSIPAmendment() : base() { }
}
