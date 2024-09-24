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
    private readonly List<SIPInstallment> _installments = [];
    public IReadOnlyCollection<SIPInstallment> Installments => _installments.AsReadOnly();
    private readonly List<CustomerSIPAmendment> _amendments = [];
    public IReadOnlyCollection<CustomerSIPAmendment> Amendments => _amendments.AsReadOnly();
    private readonly List<SIPCancellation> _cancellations = [];
    public IReadOnlyCollection<SIPCancellation> Cancellations => _cancellations.AsReadOnly();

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

        _ = Amend(StartDate, EndDate, IntervalType, Amount, PaymentType);
    }

#pragma warning disable CS8618
    protected CustomerSIP() { }

    /// <summary>
    /// Add the installment of specific date
    /// </summary>
    /// <param name="tranDetail"></param>
    /// <param name="installmentDate"></param>
    /// <exception cref="InvalidInstallmentException"></exception>
    /// <exception cref="Exception"></exception>
    public void AddInstallment(DateOnly installmentDate, UnitTransactionDetail? tranDetail = null)
    {
        var amendment = _amendments.SingleOrDefault(a =>
            DateOnly.FromDateTime(a.FromDate) <= installmentDate
            && (a.ToDate == null || a.ToDate >= installmentDate)
        );
        if (amendment == null)
        {
            throw new InvalidInstallmentException();
        }

        var interval = new SIPInstallment(
            this,
            amendment,
            amendment.Amount,
            amendment.IntervalType,
            installmentDate,
            tranDetail
        );
        _installments.Add(interval);
    }

    /// <summary>
    /// Add the installment of specific date
    /// </summary>
    /// <param name="tranDetail"></param>
    /// <param name="installmentDate"></param>
    /// <exception cref="InvalidInstallmentException"></exception>
    /// <exception cref="Exception"></exception>
    public void AddRemainingInstallments()
    {
        DateOnly installmentDate;
        do
        {
            if (_installments.Count == 0)
            {
                var amendment = _amendments.FirstOrDefault();
                if (amendment == null)
                {
                    throw new InvalidInstallmentException();
                }

                installmentDate = amendment.StartDate;
            }
            else
            {
                var lastInstallment =
                    _installments.MaxBy(i => i.InstallmentDate)
                    ?? throw new InvalidInstallmentException();

                var amendment =
                    _amendments.SingleOrDefault(a =>
                        DateOnly.FromDateTime(a.FromDate) <= lastInstallment.InstallmentDate
                        && (a.ToDate == null || a.ToDate >= lastInstallment.InstallmentDate)
                    ) ?? throw new InvalidInstallmentException();

                var defaultNextInstallmentDate = amendment.IntervalType switch
                {
                    SIPIntervalType.Monthly => _installments
                        .MaxBy(i => i.InstallmentDate)!
                        .InstallmentDate.AddMonths(1),
                    SIPIntervalType.Quarterly => _installments
                        .MaxBy(i => i.InstallmentDate)!
                        .InstallmentDate.AddMonths(3),
                    SIPIntervalType.HalfYearly => _installments
                        .MaxBy(i => i.InstallmentDate)!
                        .InstallmentDate.AddMonths(6),
                    SIPIntervalType.Yearly => _installments
                        .MaxBy(i => i.InstallmentDate)!
                        .InstallmentDate.AddYears(1),
                    _ => throw new Exception("Invalid Interval type"),
                };

                var newAmendment =
                    _amendments.SingleOrDefault(a =>
                        DateOnly.FromDateTime(a.FromDate) <= defaultNextInstallmentDate
                        && (a.ToDate == null || a.ToDate >= defaultNextInstallmentDate)
                    ) ?? throw new InvalidInstallmentException();

                if (amendment == newAmendment)
                {
                    installmentDate = defaultNextInstallmentDate;
                }
                else
                {
                    var monthGap = defaultNextInstallmentDate.Month - newAmendment.StartDate.Month;
                    installmentDate = newAmendment.StartDate.AddMonths(monthGap);
                }
            }
            if (installmentDate > DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))) // TODO: Configure from Appsettings or db later
                break;
            AddInstallment(installmentDate);
        } while (installmentDate < DateOnly.FromDateTime(DateTime.UtcNow));
    }

    // Only when first installment is missing or to just add one installment
    /// <summary>
    /// Creates the first installment if there has not been any installment yet,
    /// or create the next installment immediately after the last installment if the last installment
    /// </summary>
    /// <param name="tranDetail"></param>
    /// <exception cref="Exception"></exception>
    public void AddFirstInstallment(UnitTransactionDetail tranDetail)
    {
        var amendment =
            _amendments.SingleOrDefault(a =>
                DateOnly.FromDateTime(a.FromDate) <= DateOnly.FromDateTime(DateTime.UtcNow)
                && (a.ToDate == null || a.ToDate >= DateOnly.FromDateTime(DateTime.UtcNow))
            ) ?? throw new InvalidInstallmentException();

        DateOnly intervalDate = amendment.StartDate;
        AddInstallment(intervalDate, tranDetail);
    }

    /// <summary>
    /// Create a new amendment
    /// </summary>
    /// <param name="amendment"></param>
    public CustomerSIPAmendment Amend(
        DateOnly startDate,
        DateOnly? endDate,
        SIPIntervalType intervalType,
        decimal amount,
        SIPPaymentType? paymentType
    )
    {
        var amendment = new CustomerSIPAmendment(
            startDate,
            endDate,
            intervalType,
            amount,
            paymentType
        );
        _amendments.Add(amendment);
        return amendment;
    }

    public SIPCancellation AddCancellation()
    {
        var cancellation = new SIPCancellation(this);
        _cancellations.Add(cancellation);
        return cancellation;
    }
}
