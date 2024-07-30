namespace OpenEnd.Domain.Entities.CustomerEntites;

public class SchemeCustomer : AuditableEntity
{
    public Scheme Scheme { get; private set; }
    public decimal TotalUnits { get; private set; } = decimal.Zero;
    public bool IsDREP { get; private set; } = false;
    private readonly List<CustomerSIP> _customerSIPs = new();
    public IReadOnlyCollection<CustomerSIP> CustomerSIPs => _customerSIPs.AsReadOnly();

    public SchemeCustomer(Scheme scheme)
    {
        Scheme = scheme;
    }

#pragma warning disable CS8618
    private SchemeCustomer() { }
#pragma warning restore CS8618

    public void AddCustomerSIP(CustomerSIP customerSIP)
    {
        _customerSIPs.Add(customerSIP);
    }
}


