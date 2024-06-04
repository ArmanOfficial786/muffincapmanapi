

using System.ComponentModel.DataAnnotations.Schema;

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIP : AuditableEntity
{
   // public Guid Id { get; private set; }
    public SchemeCustomer SchemeCustomer { get; private set; }   
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    public SIPType SIPType { get; private set; }

    private readonly List<CustomerSIPParameters> _customerParameterSIPs = new();

    [NotMapped]
    public IReadOnlyCollection<CustomerSIPParameters> CutomerSIPs => _customerParameterSIPs.AsReadOnly();
    public CustomerSIP(SchemeCustomer schemeCustomer, DateOnly StartDate, DateOnly EndDate, SIPType SIPType)

    {
        SchemeCustomer = schemeCustomer;        
        this.StartDate = StartDate;
        this.SIPType = SIPType;
        this.EndDate = EndDate;
    }

#pragma warning disable CS8618 
    private CustomerSIP() { }
    public void AddCustomerParameterSIP(CustomerSIPParameters customerSIPParameters)
    {
        _customerParameterSIPs.Add(customerSIPParameters);
    }

}
