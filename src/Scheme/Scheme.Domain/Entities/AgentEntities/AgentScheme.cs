namespace MutualFund.Domain.Entities.AgentEntities;
public class SchemeAgent : BaseDatedEntity
{
    public Guid SchemeId {  get; private set; }
    public int CompanyId {  get; private set; }
    public int AgentId {  get; private set; }
    public Company Company { get; private set; }
    public Agent Agent { get; private set; }
    public Scheme Scheme { get; private set; }
    public SchemeAgent(Company company, Agent agent, Scheme schemeId)
    {
        Company = company;
        Agent = agent;
        Scheme = schemeId;
    }
#pragma warning disable CS8618

    private SchemeAgent() { }
}
