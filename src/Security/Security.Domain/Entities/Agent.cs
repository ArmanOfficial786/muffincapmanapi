namespace Security.Domain.Entities;

public class Agent(string engName, string nepName, string engAddress, string nepAddress, string pan, string regNo)
{
    public int Id { get; set; }
    public string EngName { get; set; } = engName;
    public string NepName { get; set; } = nepName;
    public string EngAddress { get; set; } = engAddress;
    public string NepAddress { get; set; } = nepAddress;
    public string Pan { get; set; } = pan;
    public string RegNo { get; set; } = regNo;
    public bool IsParent { get; set; }
    private readonly List<Branch> _branches = new();
    public IReadOnlyCollection<Branch> Branches => _branches.AsReadOnly();
}
