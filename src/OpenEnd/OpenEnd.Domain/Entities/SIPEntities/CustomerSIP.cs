namespace OpenEnd.Domain.Entities.SIPEntities;

public class CustomerSIP : AuditableEntity
{
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public SIPType SIPType { get; private set; } = SIPType.Fixed;

    private readonly List<CustomerSIPParameter> _parameters = [];
    public IReadOnlyCollection<CustomerSIPParameter> Parameters => _parameters.AsReadOnly();
    public SchemeCustomer SchemeCustomer { get; private set; }

    public CustomerSIP(SchemeCustomer schemeCustomer, DateOnly startDate, DateOnly? endDate)
    {
        SchemeCustomer = schemeCustomer;
        StartDate = startDate;
        EndDate = endDate;
    }

#pragma warning disable CS8618
    private CustomerSIP() { }
#pragma warning restore CS8618

    public void AddParameter(CustomerSIPParameter customerSIPParameters)
    {
        _parameters.Add(customerSIPParameters);
    }
}
