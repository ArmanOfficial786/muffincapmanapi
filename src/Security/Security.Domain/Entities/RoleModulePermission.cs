namespace Security.Domain.Entities;
public class RoleModulePermission
{
    public Guid? RoleId { get; set; }
    public Role Role { get; set; }

    public Guid? ModuleFunctionId { get; set; }

    public ModulePermission ModulePermission { get; set; }

    public RoleModulePermission(Role role, ModulePermission modulePermission)
    {
        Role = role;
        ModulePermission = modulePermission;
    }

}
