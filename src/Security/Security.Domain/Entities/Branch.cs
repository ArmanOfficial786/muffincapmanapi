namespace Security.Domain.Entities;

public class Branch
{
    public int Id { get; private set; }
    public string EngName { get; private set; }
    public string NepName { get; private set; }
    public string EngAddress { get; private set; }
    public string NepAddress { get; private set; }
    public Agent Agent { get; private set; }
    public bool IsParent { get; private set; }

    private readonly List<BranchRole> _branchRoles = new();
    [NotMapped]
    public IReadOnlyCollection<BranchRole> BranchRoles => _branchRoles.AsReadOnly();
    public Branch(string engName, string nepName, string engAddress, string nepAddress, Agent agent)
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Agent = agent;
    }

#pragma warning disable CS8618
    private Branch() { }
}
