namespace OpenEnd.Domain.Entities.CustomerEntites;

public class SchemeCustomer : AuditableEntity
{
    public Scheme Scheme { get; private set; }
    public decimal TotalUnits { get; private set; } = decimal.Zero;
    public bool IsDREP { get; private set; } = false;
    private readonly List<CustomerSIP> _customerSIPs = [];
    public IReadOnlyCollection<CustomerSIP> CustomerSIPs => _customerSIPs.AsReadOnly();

    public SchemeCustomer(Scheme scheme)
    {
        Scheme = scheme;
        VerificationStatus = Security.Domain.Enums.VerificationStatus.Submitted;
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
}


