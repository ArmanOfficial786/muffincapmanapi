namespace Security.Domain.Entities;
public class UserModulePermission
{
    public User User { get; set; }

    public ModulePermission ModulePermission { get; set; }

    public UserModulePermission(User user, ModulePermission modulePermission)
    {
        User = user;
        ModulePermission = modulePermission;
    }
}
