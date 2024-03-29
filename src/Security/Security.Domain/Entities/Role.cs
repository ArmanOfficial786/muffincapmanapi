using Microsoft.AspNetCore.Identity;

namespace Security.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string Desc { get; set; }
    // public Status Status { get; set; }
    public string EntryBy { get; set; } = "";
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; set; }
    public List<User>? Users { get; set; } = new List<User>();
    public List<RoleModulePermission> RoleModulePermissions { get; set; } = new List<RoleModulePermission>();
    public Guid OfficeId { get; set; } = Guid.Parse("187cda14-9844-42e7-99ba-b8d4f0d59c3a");
    public List<Module>? Modules { get; set; }

    public Role(string name, string desc, string officeId)
    {
        Name = name;
        Desc = desc;
        OfficeId = Guid.Parse(officeId);
    }

}
