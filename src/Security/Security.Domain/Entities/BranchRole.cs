using Security.Domain.Entities.BaseEntities;

namespace Security.Domain.Entities;
public class BranchRole : AuditableEntity
{
    public Role Role { get; private set; }
    public BranchRole(Role role)
    {
        Role = role;
    }

#pragma warning disable CS8618
    private BranchRole() { }
}
