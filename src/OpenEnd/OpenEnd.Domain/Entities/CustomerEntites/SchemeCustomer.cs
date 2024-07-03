namespace OpenEnd.Domain.Entities.CustomerEntites;
public class SchemeCustomer : AuditableEntity
{
    public Branch Branch { get; private set; }
    public Scheme Scheme { get; private set; }
    public decimal TotalUnits { get; private set; }
    public bool IsDREP { get; private set; }


    private readonly List<CustomerSIP> _customerSIPs = new();

    public IReadOnlyCollection<CustomerSIP> CutomerSIPs => _customerSIPs.AsReadOnly();
    public SchemeCustomer(Branch branch,
                          Scheme scheme,
                          decimal TotalUnits,                          
                          bool IsDREP)
    {
        Branch = branch;
        Scheme = scheme;
        this.TotalUnits = TotalUnits;
        this.IsDREP = IsDREP;
        
    }
#pragma warning disable CS8618

    private SchemeCustomer() { }


    public void AddCustomerSIP(CustomerSIP customerSIP)
    {
        _customerSIPs.Add(customerSIP);
    }
}

