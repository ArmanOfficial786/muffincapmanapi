
using Security.Domain.Entities.BaseEntities;

namespace OpenEnd.Domain.Entities.CustomerEntites;
public class SchemeCustomer : AuditableEntity
{
    public Branch Branch { get; private set; }
    public Scheme Scheme { get; private set; }
    public Person? Person { get; private set; }
    public Institution? Institution { get; private set; }
    public decimal TotalUnits { get; private set; }
    public bool IsSIP { get; private set; }
    public bool IsDERP { get; private set; }
    public SchemeCustomer(Branch branch,
                          Scheme scheme,
                          Person? person,
                          Institution? institution,
                          decimal TotalUnits,
                          bool IsSIP,
                          bool IsDERP)
    {
        Branch = branch;
        Scheme = scheme;
        Institution = institution;
        Person = person;
        this.TotalUnits = TotalUnits;
        this.IsDERP = IsDERP;
        this.IsSIP = IsSIP;
    }
#pragma warning disable CS8618

    private SchemeCustomer() { }
}

