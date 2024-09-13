using System.Text.Json.Serialization;
using AutoMapper;

namespace Security.Application.ViewModels;
public class RoleViewModel
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public string? Desc { get; init; }
    public List<ModulePermissionViewModel>? ModulePermissions { get; init; }

    public RoleViewModel() { }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Role, RoleViewModel>();
            _ = CreateMap<CompanyRole, RoleViewModel>()
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, options => options.MapFrom(props => props.Role.RoleModulePermissions));
            _ = CreateMap<AgentRole, RoleViewModel>()
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, options => options.MapFrom(props => props.Role.RoleModulePermissions));
            _ = CreateMap<BranchRole, RoleViewModel>()
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, options => options.MapFrom(props => props.Role.RoleModulePermissions));
        }
    }
}

public class RoleListViewModel
{
    public Guid Id { get; set; }
    public string? Name { get; private set; }
    public string? Desc { get; private set; }
    [JsonIgnore]
    public DateOnly? ToDate { get; private set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Role, RoleListViewModel>();
            _ = CreateMap<CompanyRole, RoleListViewModel>()
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc));
            _ = CreateMap<AgentRole, RoleListViewModel>()
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc));
            _ = CreateMap<BranchRole, RoleListViewModel>()
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc));
            _ = CreateMap<UserRole, RoleListViewModel>()
                .ForMember(x => x.Id, options => options.MapFrom(prop => prop.Role.Id))
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, options => options.MapFrom(prop => prop.Role.Desc));
        }
    }
}
