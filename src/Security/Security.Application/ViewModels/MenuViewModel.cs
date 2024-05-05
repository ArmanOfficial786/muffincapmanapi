using AutoMapper;

namespace Security.Application.ViewModels;
public class MenuViewModel
{
    public Guid Id { get; private set; }
    public Guid? ParentId { get; private set; }
    public string? MenuText { get; private set; }
    public string? ToolTip { get; private set; }
    public int OrderNo { get; private set; }
    public string? Url { get; private set; }
    public string? Icon { get; private set; }
    public string? Color { get; private set; }
    public bool Active { get; private set; }
    public List<MenuViewModel>? Children { get; private set; }

    public MenuViewModel(
        Guid id,
        string? menuText,
        string? toolTip,
        List<MenuViewModel>? children
    )
    {
        Id = id;
        MenuText = menuText;
        ToolTip = toolTip;
        Children = children;
    }

    public MenuViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Menu, MenuViewModel>()
                .ForMember(x => x.ParentId, options => options.MapFrom(MapParentId));
        }

        private Guid? MapParentId(Menu menu, MenuViewModel vm)
        {
            if (menu.Parent == null)
            {
                return null;
            }
            return menu.Parent.Id;
        }
    }
}

public class UserWithRoleViewModel
{
    public Guid Id { get; private set; }
    public List<UserRoleViewModel> Roles { get; private set; } = [];
    public List<ModulePermissionForUserRoleViewModel> UserModulePermissionList { get; private set; } = [];

    public UserWithRoleViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<User, UserWithRoleViewModel>()
                .ForMember(x => x.Roles, options => options.MapFrom(prop => prop.UserRoles))
                .ForMember(x => x.UserModulePermissionList, options => options.MapFrom(prop => prop.UserModulePermissions));
        }
    }
}

public class UserRoleViewModel
{
    public List<ModulePermissionForUserRoleViewModel> ModulePermissions { get; private set; } = [];

    public UserRoleViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<UserRole, UserRoleViewModel>()
                .ForMember(x => x.ModulePermissions, options => options.MapFrom(prop => prop.Role.RoleModulePermissions));
        }
    }
}

public class ModulePermissionForUserRoleViewModel
{
    public Permission Permission { get; private set; }
    public ModuleForUserRoleViewModel RoleModule { get; private set; } = new();

    public ModulePermissionForUserRoleViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<RoleModulePermission, ModulePermissionForUserRoleViewModel>()
                .ForMember(x => x.Permission, options => options.MapFrom(prop => prop.ModulePermission.Permission))
                .ForMember(x => x.RoleModule, options => options.MapFrom(prop => prop.ModulePermission.Module));

            CreateMap<UserModulePermission, ModulePermissionForUserRoleViewModel>()
                .ForMember(x => x.Permission, options => options.MapFrom(prop => prop.ModulePermission.Permission))
                .ForMember(x => x.RoleModule, options => options.MapFrom(prop => prop.ModulePermission.Module));
        }
    }
}

public class ModuleForUserRoleViewModel
{
    public string? ApplicationName { get; private set; }
    public string? Name { get; private set; }
    public MenuViewModel MenuDetail { get; private set; } = new();

    public ModuleForUserRoleViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Module, ModuleForUserRoleViewModel>()
                .ForMember(x => x.ApplicationName, options => options.MapFrom(prop => prop.Application.Name))
                .ForMember(x => x.MenuDetail, options => options.MapFrom(prop => prop.Menu));
        }
    }
}
