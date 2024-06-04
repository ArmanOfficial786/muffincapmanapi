using MutualFund.Domain.Entities.NavEntities;
using OpenEnd.Domain.Entities.SIPEntities;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenEnd.Domain.Entities.CustomerEntites;
public class SchemeCustomer : AuditableEntity
{
    public Branch Branch { get; private set; }
    public Scheme Scheme { get; private set; }
    public Person? Person { get; private set; }
    public Institution? Institution { get; private set; }
    public decimal TotalUnits { get; private set; }
    public bool IsDREP { get; private set; }


    private readonly List<CustomerSIP> _customerSIPs = new();

    [NotMapped]
    public IReadOnlyCollection<CustomerSIP> CutomerSIPs => _customerSIPs.AsReadOnly();
    public SchemeCustomer(Branch branch,
                          Scheme scheme,
                          Person? person,
                          Institution? institution,
                          decimal TotalUnits,                          
                          bool IsDREP)
    {
        Branch = branch;
        Scheme = scheme;
        Institution = institution;
        Person = person;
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

