//using System.ComponentModel.DataAnnotations.Schema;

//namespace OpenEnd.Domain.Entities.SIPEntities;
//public class CustomerSIP : AuditableEntity
//{
//    public SchemeCustomer SchemeCustomer { get; private set; }
//    public DateOnly StartDate { get; private set; }
//    public DateOnly? EndDate { get; private set; }
//    public SIPType SIPType { get; private set; }

//    private readonly List<CustomerSIPParameters> _customerParameterSIPs = new();
//    public IReadOnlyCollection<CustomerSIPParameters> CutomerSIPs => _customerParameterSIPs.AsReadOnly();
//    public CustomerSIP(SchemeCustomer schemeCustomer, DateOnly StartDate, DateOnly? EndDate, SIPType SIPType)
//    {
//        SchemeCustomer = schemeCustomer;
//        this.StartDate = StartDate;
//        this.SIPType = SIPType;
//        this.EndDate = EndDate;
//    }
//#pragma warning disable CS8618 
//    private CustomerSIP() { }
//    public void AddCustomerParameterSIP(CustomerSIPParameters customerSIPParameters)
//    {
//        _customerParameterSIPs.Add(customerSIPParameters);
//    }
//}
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenEnd.Domain.Entities.SIPEntities;

public class CustomerSIP : AuditableEntity
{
     
    public SchemeCustomer SchemeCustomer { get; set; }
    public Guid  SchemeCustomerId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPType SIPType { get; set; }

    private readonly List<CustomerSIPParameters> _customerParameterSIPs = new();
    public IReadOnlyCollection<CustomerSIPParameters> CustomerParameterSIPs => _customerParameterSIPs.AsReadOnly();

    public CustomerSIP(SchemeCustomer schemeCustomer, DateOnly startDate, DateOnly? endDate, SIPType sIPType)
    {
         
        SchemeCustomer = schemeCustomer;
        SchemeCustomerId = schemeCustomer.Id;
        StartDate = startDate;
        EndDate = endDate;
        SIPType = sIPType;
    }

#pragma warning disable CS8618
    private CustomerSIP() { }
#pragma warning restore CS8618

    public void AddCustomerParameterSIP(CustomerSIPParameters customerSIPParameters)
    {
        _customerParameterSIPs.Add(customerSIPParameters);
    }
}
