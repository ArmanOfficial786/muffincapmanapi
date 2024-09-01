using OpenEnd.Domain.Entities.TransactionEntities;
using OpenEnd.Domain.Exceptions;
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
    private readonly List<CustomerSIPInterval> _intervals = [];
    public IReadOnlyCollection<CustomerSIPInterval> Intervals => _intervals.AsReadOnly();
    private readonly List<CustomerSIPAmendment> _amendments = [];
    public IReadOnlyCollection<CustomerSIPAmendment> Amendments => _amendments.AsReadOnly();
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

        _amendments.Add(new(EndDate, SIPType, IntervalType, Amount, PaymentType));
    }

#pragma warning disable CS8618
    protected CustomerSIP() { }

    /// <summary>
    /// Add the interval of specific date
    /// </summary>
    /// <param name="tranDetail"></param>
    /// <param name="intervalDate"></param>
    /// <exception cref="InvalidIntervalException"></exception>
    /// <exception cref="Exception"></exception>
    public void AddInterval(UnitTransactionDetail tranDetail, DateOnly intervalDate)
    {
        var amendment = _amendments.SingleOrDefault(a =>
            DateOnly.FromDateTime(a.FromDate) <= intervalDate && (a.ToDate == null || a.ToDate >= intervalDate));
        if (amendment == null)
        {
            throw new InvalidIntervalException();
        }

        var interval = new CustomerSIPInterval(amendment.Amount, amendment.IntervalType, intervalDate, tranDetail);
        _intervals.Add(interval);
    }

    // Only when first installment is missing or to just add one installment
    /// <summary>
    /// Creates the first installment if there has not been any installment yet,
    /// or create the next installment immediately after the last installment if the last installment
    /// </summary>
    /// <param name="tranDetail"></param>
    /// <exception cref="Exception"></exception>
    public void AddInterval(UnitTransactionDetail tranDetail)
    {
        DateOnly intervalDate;
        if (_intervals.Count > 0)
        {
            intervalDate = DateOnly.FromDateTime(DateTime.UtcNow);
        }
        else
        {
            intervalDate = IntervalType switch
            {
                SIPIntervalType.Monthly => _intervals.MaxBy(i => i.IntervalDate)!.IntervalDate.AddMonths(1),
                SIPIntervalType.Quarterly => _intervals.MaxBy(i => i.IntervalDate)!.IntervalDate.AddMonths(4),
                SIPIntervalType.Yearly => _intervals.MaxBy(i => i.IntervalDate)!.IntervalDate.AddYears(1),
                _ => throw new Exception("Invalid Interval type"),
            };
        }
        AddInterval(tranDetail, intervalDate);
    }

    /// <summary>
    /// Create a new amendment
    /// </summary>
    /// <param name="amendment"></param>
    public void Amend(CustomerSIPAmendment amendment)
    {
        EndDate = amendment.EndDate;
        SIPType = amendment.SIPType;
        IntervalType = amendment.IntervalType;
        Amount = amendment.Amount;
        PaymentType = amendment.PaymentType;

        _amendments.SingleOrDefault(a => !a.IsTerminated)?.Terminate();
        _amendments.Add(amendment);
    }
}
