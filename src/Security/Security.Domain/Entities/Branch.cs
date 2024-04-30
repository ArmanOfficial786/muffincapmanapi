using System.Data;

namespace Security.Domain.Entities;

public class Branch : AuditableEntity
{
    [MaxLength(256)]
    public string EngName { get; private set; }
    [MaxLength(256)]
    public string NepName { get; private set; }
    [MaxLength(500)]
    public string EngAddress { get; private set; }
    [MaxLength(500)]
    public string NepAddress { get; private set; }
    public Agent Agent { get; private set; }
    public bool IsParent { get; private set; }

    private readonly List<BranchRole> _rolesForUser = new();
    public IReadOnlyCollection<BranchRole> RolesForUser => _rolesForUser.AsReadOnly();
    public AgentRole? Role { get; private set; }
    public Branch(
        string engName,
        string nepName,
        string engAddress,
        string nepAddress,
        Agent agent,
        bool isParent,
        AgentRole? role
    )
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Agent = agent;
        IsParent = isParent;
        Role = role;
    }

#pragma warning disable CS8618
    private Branch() { }

    public void Update(
        string engName,
        string nepName,
        string engAddress,
        string nepAddress,
        Agent agent,
        AgentRole role
    )
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Agent = agent;
        Role = role;
    }

    public void AddBranchRole(BranchRole role)
    {
        _rolesForUser.Add(role);
    }
}
