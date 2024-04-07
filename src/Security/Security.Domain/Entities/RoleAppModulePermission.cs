namespace Security.Domain.Entities;
#pragma warning disable CA1711
public class RoleAppModulePermission
{
    public Role Role { get; private set; }
    public AppModulePermission ModulePermission { get; private set; }

    public RoleAppModulePermission(Role role, AppModulePermission modulePermission)
    {
        Role = role;
        ModulePermission = modulePermission;
    }

#pragma warning disable CS8618
    private RoleAppModulePermission() { }
}
