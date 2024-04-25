namespace Security.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string Desc { get; set; }
    public string EntryBy { get; set; } = "";
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; set; }

    private readonly List<Agent> _agents = new();
    [NotMapped]
    public IReadOnlyCollection<Agent> agents => _agents.AsReadOnly();

    private readonly List<Branch> _branches = new();
    [NotMapped]
    public IReadOnlyCollection<Branch> branches => _branches.AsReadOnly();

    private readonly List<RoleModulePermission> _roleModulePermissions = new();

    public IReadOnlyCollection<RoleModulePermission> RoleModulePermissions => _roleModulePermissions.AsReadOnly();

    public Role(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }

    public void AddRoleModulePermission(ModulePermission permission)
    {
        _roleModulePermissions.Add(new RoleModulePermission(this, permission));
    }

    public void AddToBranch(Branch branch)
    {
        _branches.Add(branch);
    }

    public void AddAgentToRole(Agent agent)
    {
        _agents.Add(agent);
    }

}
