using Shared.Domain.Enums;

namespace OpenEnd.Domain.Entities.SIPEntities;

public class CustomerSIP : AuditableEntity
{
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public SIPType SIPType { get; private set; } = SIPType.Fixed;
    public SIPIntervalType IntervalType { get; private set; }
    public decimal Amount { get; private set; }
    public SIPPaymentType? PaymentType { get; private set; } // null means payment is done manually
    public SchemeCustomer SchemeCustomer { get; private set; }
    public Status status { get; private set; } = Status.Inactive;
    public CustomerSIP(
        SchemeCustomer schemeCustomer,
        DateOnly startDate,
        DateOnly? endDate,
        SIPIntervalType intervalType,
        decimal amount
    )
    {
        SchemeCustomer = schemeCustomer;
        StartDate = startDate;
        EndDate = endDate;
        IntervalType = intervalType;
        Amount = amount;
    }

#pragma warning disable CS8618
    private CustomerSIP() { }
}
