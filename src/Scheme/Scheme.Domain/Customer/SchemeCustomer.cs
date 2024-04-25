

namespace Scheme.Domain.Customer;
public class SchemeCustomer
{
    public int CompanyId { get; set; }
    public Guid AgentId { get; set; }
    public Guid SchemeId { get; set; }
    public Guid PersonId { get; set; }
    public Guid InstitutionId { get; set; }
    public decimal TotalUnits { get; set; }
    public bool IsSIP { get; set; }
    public bool IsDERP { get; set; }

}
