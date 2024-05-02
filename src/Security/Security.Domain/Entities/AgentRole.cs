using Security.Domain.Entities.BaseEntities;

namespace Security.Domain.Entities;
public class AgentRole : AuditableEntity
{
    public Role Role { get; private set; }

    public AgentRole(Role role)
    {
        Role = role;
    }

#pragma warning disable CS8618
    private AgentRole() { }
}
