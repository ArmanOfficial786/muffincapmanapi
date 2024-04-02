using Security.Domain.Enums;

namespace Security.Domain.Entities;

#pragma warning disable CA1711
public class AppModulePermission(string id, AppModule module, Permission permission)
{
    public Guid Id { get; set; } = Guid.Parse(id);
    public Guid ModuleId { get; set; }
    public AppModule Module { get; set; } = module;
    public Permission Permission { get; set; } = permission;
    public List<Role>? Roles { get; set; }
}
