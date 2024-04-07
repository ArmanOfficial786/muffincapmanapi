using Security.Domain.Enums;

namespace Security.Domain.Entities;

#pragma warning disable CA1711
public class AppModulePermission
{
    public Guid Id { get; private set; }
    public Guid ModuleId { get; private set; }
    public AppModule Module { get; private set; }
    public Permission Permission { get; private set; }

    private readonly List<Role> _roles = new();
    [NotMapped]
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

    public AppModulePermission(AppModule module, Permission permission)
    {
        Module = module;
        Permission = permission;
    }

#pragma warning disable CS8618
    private AppModulePermission() { }
}
