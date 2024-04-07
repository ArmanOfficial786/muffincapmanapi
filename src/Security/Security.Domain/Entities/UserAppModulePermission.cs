using System.ComponentModel.DataAnnotations;

namespace Security.Domain.Entities;
#pragma warning disable CA1711
public class UserAppModulePermission
{
    [Key]
    public User User { get; private set; }
    [Key]
    public AppModulePermission ModulePermission { get; private set; }

    public UserAppModulePermission(User user, AppModulePermission modulePermission)
    {
        User = user;
        ModulePermission = modulePermission;
    }

#pragma warning disable CS8618
    private UserAppModulePermission() { }
}
