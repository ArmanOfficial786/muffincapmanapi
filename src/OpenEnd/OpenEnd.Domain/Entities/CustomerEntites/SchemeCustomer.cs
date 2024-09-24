using OpenEnd.Domain.Entities.TransactionEntities;

namespace OpenEnd.Domain.Entities.CustomerEntites;

public class SchemeCustomer : AuditableEntity
{
    public Scheme Scheme { get; private set; }
    public Customer Customer { get; private set; }
    public decimal TotalUnits { get; private set; } = decimal.Zero;
    public bool IsDREP { get; private set; } = false;
    private readonly List<CustomerSIP> _customerSIPs = [];
    public IReadOnlyCollection<CustomerSIP> CustomerSIPs => _customerSIPs.AsReadOnly();
    private readonly List<UnitTransaction> _transactions = [];
    public IReadOnlyCollection<UnitTransaction> Transactions => _transactions.AsReadOnly();

    public SchemeCustomer(Scheme scheme, Customer customer)
    {
        Scheme = scheme;
        Customer = customer;
    }

#pragma warning disable CS8618
    private SchemeCustomer() { }
#pragma warning restore CS8618

    public CustomerSIP AddCustomerSIP(DateOnly startDate, DateOnly? endDate, SIPIntervalType intervalType, decimal amount)
    {
        var sip = new CustomerSIP(this, startDate, endDate, intervalType, amount);
        _customerSIPs.Add(sip);
        return sip;
    }

    public UnitTransaction AddTransaction(TransactionSource transactionSource)
    {
        var tran = new UnitTransaction(this, transactionSource);
        _transactions.Add(tran);
        return tran;
    }
}


