using Security.Domain.Entities.BaseEntities;

namespace MutualFund.Domain.Entities.AgentEntities;
public class SchemeAgent : AuditableEntity
{
    public Guid SchemeId { get; private set; }

    public Guid AgentId { get; private set; }

    public Agent Agent { get; private set; }
    public Scheme Scheme { get; private set; }
    public SchemeAgent(Agent agent,
                       Scheme schemeId)
    {
        Agent = agent;
        Scheme = schemeId;
    }
#pragma warning disable CS8618

    private SchemeAgent() { }


}
