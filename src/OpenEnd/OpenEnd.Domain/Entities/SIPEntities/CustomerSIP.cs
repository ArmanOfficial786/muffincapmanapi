namespace OpenEnd.Domain.Entities.SIPEntities;

public class CustomerSIP : AuditableEntity
{
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPType SIPType { get; set; } = SIPType.Fixed;

    private readonly List<CustomerSIPParameters> _parameters = new();
    public IReadOnlyCollection<CustomerSIPParameters> Parameters => _parameters.AsReadOnly();

    public CustomerSIP(DateOnly startDate, DateOnly? endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

#pragma warning disable CS8618
    private CustomerSIP() { }
#pragma warning restore CS8618

    public void AppParameter(CustomerSIPParameters customerSIPParameters)
    {
        _parameters.Add(customerSIPParameters);
    }
}
