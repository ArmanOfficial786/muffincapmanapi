using AutoMapper;

namespace Security.Application.ViewModels;

public record UserViewModel
{
    public Guid Id { get; private set; }
    public string? UserName { get; private set; }
    public string? FirstName { get; private set; }
    public string? MiddleName { get; private set; }
    public string? LastName { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }
    public string? Contact { get; private set; }
    public Guid BranchId { get; private set; }
    public string? BranchName { get; private set; }
    public bool EmailConfirmed { get; private set; }
    public List<ModulePermissionViewModel> UserModulePermissionList { get; private set; } = [];
    public List<RoleListViewModel> RoleList { get; set; } = [];

    public UserViewModel() { }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<User, UserViewModel>()
                .ForMember(x => x.UserModulePermissionList, options => options.MapFrom(prop => prop.UserModulePermissions))
                .ForMember(x => x.BranchId, options => options.MapFrom(prop => prop.BranchUsers.First(x => x.ToDate == null).Branch.Id))
                .ForMember(x => x.BranchName, options => options.MapFrom(prop => prop.BranchUsers.First(x => x.ToDate == null).Branch.EngName))
                .ForMember(x => x.RoleList, options => options.MapFrom(prop => prop.UserRoles.Where(x => x.ToDate == null)));
        }
    }
}

public record UserListViewModel
{
    public Guid Id { get; private set; }
    public string? UserName { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }
    public bool Active { get; private set; }

    public UserListViewModel() { }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<User, UserListViewModel>()
                .ForMember(x => x.Active, options => options.MapFrom(u => u.UserStatuses.Any(us => us.ToDate == null)));
        }
    }
}
