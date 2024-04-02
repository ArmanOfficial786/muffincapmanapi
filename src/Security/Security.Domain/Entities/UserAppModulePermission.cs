namespace Security.Domain.Entities;
#pragma warning disable CA1711
public class UserAppModulePermission(User user, AppModulePermission modulePermission)
{
    public User User { get; set; } = user;
    public AppModulePermission ModulePermission { get; set; } = modulePermission;
}
