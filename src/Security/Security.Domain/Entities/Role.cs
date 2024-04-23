namespace Security.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string Desc { get; set; }
    public string EntryBy { get; set; } = "";
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; set; }

    private readonly List<RoleModulePermission> _roleModulePermissions = new();
    [NotMapped]
    public IReadOnlyCollection<RoleModulePermission> RoleModulePermissions => _roleModulePermissions.AsReadOnly();

    public Role(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }

    public void AddRoleModulePermission(RoleModulePermission permission)
    {
        _roleModulePermissions.Add(permission);
    }

    public void AddToBranch(Branch branch)
    {
        _branches.Add(branch);
    }

}
