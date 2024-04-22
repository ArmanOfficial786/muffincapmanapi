namespace Security.Domain.Entities;
public class AgentRole
{
    public int Id { get; private set; }
    public Agent Agent { get; private set; }
    public Role Role { get; private set; }
    public DateTime FromDate { get; private set; }
    public DateTime? ToDate { get; private set; }

    public AgentRole(Role role, Agent agent)
    {
        Agent = agent;
        Role = role;
        FromDate = DateTime.UtcNow;
    }

#pragma warning disable CS8618
    private AgentRole() { }
}
