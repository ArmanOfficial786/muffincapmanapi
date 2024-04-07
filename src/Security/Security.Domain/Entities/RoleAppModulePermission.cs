namespace Security.Domain.Entities;
#pragma warning disable CA1711
public class RoleAppModulePermission(Role role, AppModulePermission modulePermission)
{
    public Guid? RoleId { get; set; }
    public Role Role { get; set; } = role;

    public Guid? ModuleFunctionId { get; set; }

    public AppModulePermission ModulePermission { get; set; } = modulePermission;
}
