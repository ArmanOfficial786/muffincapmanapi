using AutoMapper;

namespace Security.Application.ViewModels;
public class MenuViewModel
{
    public Guid Id { get; private set; }
    public Guid ParentId { get; private set; }
    public string? MenuText { get; private set; }
    public string? ToolTip { get; private set; }
    public int OrderNo { get; private set; }
    public string? Url { get; private set; }
    public string? Icon { get; private set; }
    public string? Color { get; private set; }
    public bool Active { get; private set; }
    public List<MenuViewModel>? Children { get; private set; }

    public MenuViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Menu, MenuViewModel>();
        }
    }
}

public class UserWithRoleViewModel
{
    public Guid Id { get; private set; }
    public List<UserRoleViewModel> UserRoles { get; private set; } = [];
}

public class UserRoleViewModel
{
    public List<ModulePermissionForUserRoleViewModel>? ModulePermissions { get; private set; } = [];
}

public class ModulePermissionForUserRoleViewModel
{
    public Permission Permission { get; private set; }
    public List<ModuleForUserRoleViewModel> zz { get; private set; } = [];

    public ModulePermissionForUserRoleViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<RoleModulePermission, ModulePermissionForUserRoleViewModel>()
                .ForMember(x => x.Permission, options => options.MapFrom(prop => prop.ModulePermission.Permission));
        }
    }
}

public class ModuleForUserRoleViewModel
{
    public string? ApplicationName { get; set; }
    public string? Name { get; set; }

    public ModuleForUserRoleViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Module, ModuleForUserRoleViewModel>()
                .ForMember(x => x.ApplicationName, options => options.MapFrom(prop => prop.Application.Name));
        }
    }
}
