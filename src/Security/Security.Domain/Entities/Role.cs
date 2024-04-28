namespace Security.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string Desc { get; set; }
    public User? EntryBy { get; private set; }
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; set; }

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
}
