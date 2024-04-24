namespace Security.Domain.Entities;

public class Agent
{
    public int Id { get; set; }
    [MaxLength(250)]
    public string EngName { get; set; }
    [MaxLength(250)]
    public string NepName { get; set; }
    [MaxLength(500)]
    public string EngAddress { get; set; }
    [MaxLength(500)]
    public string NepAddress { get; set; }
    [Length(9, 9)]
    public string Pan { get; set; }
    [MaxLength(20)]
    public string RegNo { get; set; }
    public bool IsParent { get; set; }
    private readonly List<Branch> _branches = new();
    public IReadOnlyCollection<Branch> Branches => _branches.AsReadOnly();
    private readonly List<AgentRole> _agentRoles = new();
    [NotMapped]
    public IReadOnlyCollection<AgentRole> AgentRoles => _agentRoles.AsReadOnly();

#pragma warning disable CS8618
    public Agent() { }

    public Agent(string engName, string nepName, string engAddress, string nepAddress, string pan, string regNo, bool isparent)
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Pan = pan;
        RegNo = regNo;
        IsParent = isparent;
    }

    public void AddAgentRole(Role role)
    {
        _agentRoles.Add(new AgentRole(role, this));
    }
}
