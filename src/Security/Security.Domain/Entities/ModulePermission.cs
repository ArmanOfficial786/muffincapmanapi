using Security.Domain.Enums;

namespace Security.Domain.Entities;

public class ModulePermission
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }
    public Module Module { get; set; }
    public Permission Permission { get; set; }
    public List<Role>? Roles { get; set; }
    public ModulePermission(string id, Module module, Permission permission)
    {
        Id = Guid.Parse(id);
        Module = module;
        Permission = permission;
    }
}
