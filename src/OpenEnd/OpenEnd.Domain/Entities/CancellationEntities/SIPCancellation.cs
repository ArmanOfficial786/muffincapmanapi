namespace OpenEnd.Domain.Entities.CancellationEntities;

public class SIPCancellation : AuditableEntity
{
    public CustomerSIP CustomerSIP { get; private set; }
    public SIPCancellation(CustomerSIP customerSIP)
    {
        CustomerSIP = customerSIP;        
    }

#pragma warning disable CS8618
    protected SIPCancellation() { }
    public void SetCustomerSIP(CustomerSIP customerSIP)
    {
        CustomerSIP = customerSIP ?? throw new ArgumentNullException(nameof(customerSIP));
    }
        
}
