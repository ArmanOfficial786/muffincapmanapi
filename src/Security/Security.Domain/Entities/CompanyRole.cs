using Security.Domain.Entities.BaseEntities;

namespace Security.Domain.Entities;
public class CompanyRole : AuditableEntity
{
    public Role Role { get; private set; }

    public CompanyRole(Role role)
    {
        Role = role;
    }
#pragma warning disable CS8618
    private CompanyRole() { }
}
