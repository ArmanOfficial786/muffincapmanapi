using AutoMapper;

namespace Security.Application.ViewModels;

public record UserViewModel
{
    public Guid Id { get; private set; }
    public string? UserName { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }
    public Guid BranchId { get; private set; }
    public string? BranchName { get; private set; }
    public List<ModulePermissionViewModel> UserModulePermissionList { get; private set; } = [];
    public List<RoleListViewModel> RoleList { get; private set; } = [];

    public UserViewModel() { }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<User, UserViewModel>()
                .ForMember(x => x.UserModulePermissionList, options => options.MapFrom(prop => prop.UserModulePermissions))
                .ForMember(x => x.BranchId, options => options.MapFrom(prop => prop.BranchUsers.First(x => x.ToDate == null).Branch.Id))
                .ForMember(x => x.BranchName, options => options.MapFrom(prop => prop.BranchUsers.First(x => x.ToDate == null).Branch.EngName))
                .ForMember(x => x.RoleList, options => options.MapFrom(prop => prop.UserRoles));
        }
    }
}

public record UserListViewModel
{
    public Guid Id { get; private set; }
    public string? UserName { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }

    public UserListViewModel() { }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<User, UserListViewModel>();
        }
    }
}
