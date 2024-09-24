namespace OpenEnd.Domain.Entities.SIPEntities;

public class CustomerSIPAmendment : AuditableEntity
{
    public DateOnly StartDate { get; private set; }

    [Description("End Date")]
    public DateOnly? EndDate { get; private set; }
    public SIPType SIPType { get; private set; } = SIPType.Fixed;
    public SIPIntervalType IntervalType { get; private set; }
    public decimal Amount { get; private set; }
    public SIPPaymentType? PaymentType { get; private set; } // null means payment is done manually

    public CustomerSIPAmendment(
        DateOnly startDate,
        DateOnly? endDate,
        SIPIntervalType intervalType,
        decimal amount,
        SIPPaymentType? paymentType
    )
    {
        StartDate = startDate;
        EndDate = endDate;
        IntervalType = intervalType;
        Amount = amount;
        PaymentType = paymentType;
    }

#pragma warning disable CS8618
    private CustomerSIPAmendment()
        : base() { }
}
