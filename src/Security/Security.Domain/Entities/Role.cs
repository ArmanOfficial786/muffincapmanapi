using Microsoft.AspNetCore.Identity;

namespace Security.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public Branch Branch { get; set; }
    public string Desc { get; set; }
    public string EntryBy { get; set; } = "";
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; set; }
    public List<User>? Users { get; set; } = new List<User>();
    public List<RoleModulePermission> RoleModulePermissions { get; set; } = new List<RoleModulePermission>();
    public List<Module>? Modules { get; set; }

    public Role(Branch branch, string name, string desc)
    {
        Name = name;
        Branch = branch;
        Desc = desc;
    }

}
