using Microsoft.AspNetCore.Identity;

namespace Security.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public List<Branch> Branches { get; set; } = new();
    public List<Agent> Agents { get; set; } = new();
    public string Desc { get; set; }
    public string EntryBy { get; set; } = "";
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; set; }
    public List<User>? Users { get; set; } = [];
    public List<RoleAppModulePermission> RoleModulePermissions { get; set; } = [];
    public List<AppModule>? Modules { get; set; }

    public Role(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }

}
