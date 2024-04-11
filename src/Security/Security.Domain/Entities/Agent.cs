namespace Security.Domain.Entities;

public class Agent
{
    public int Id { get; set; }
    public string EngName { get; set; }
    public string NepName { get; set; }
    public string EngAddress { get; set; }
    public string NepAddress { get; set; }
    public string Pan { get; set; }
    public string RegNo { get; set; }
    public bool IsParent { get; set; }
    private readonly List<Branch> _branches = new();
    public IReadOnlyCollection<Branch> Branches => _branches.AsReadOnly();
    private readonly List<AgentRole> _agentRoles = new();
    [NotMapped]
    public IReadOnlyCollection<AgentRole> AgentRoles => _agentRoles.AsReadOnly();

    public Agent(string engName, string nepName, string engAddress, string nepAddress, string pan, string regNo)
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Pan = pan;
        RegNo = regNo;
    }
}
