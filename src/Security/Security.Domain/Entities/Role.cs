using Microsoft.AspNetCore.Identity;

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

    private readonly List<User> _users = new();
    [NotMapped]
    public IReadOnlyCollection<User> users => _users.AsReadOnly();

    private readonly List<RoleAppModulePermission> _roleModulePermissions = new();
    [NotMapped]
    public IReadOnlyCollection<RoleAppModulePermission> RoleModulePermissions => _roleModulePermissions.AsReadOnly();

    public Role(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }

}
