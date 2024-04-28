using AutoMapper;

namespace Security.Application.ViewModels;
public class RoleViewModel
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public string? Desc { get; init; }
    public List<Guid>? ModulePermissions { get; init; }

    public RoleViewModel()
    {
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Role, RoleViewModel>();
            CreateMap<CompanyRole, RoleViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, vm => vm.MapFrom(props => props.Role.RoleModulePermissions.Select(p => p.ModulePermission.Id).ToList()));
            CreateMap<AgentRole, RoleViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, vm => vm.MapFrom(props => props.Role.RoleModulePermissions.Select(p => p.ModulePermission.Id).ToList()));
            CreateMap<BranchRole, RoleViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, vm => vm.MapFrom(props => props.Role.RoleModulePermissions.Select(p => p.ModulePermission.Id).ToList()));
        }
    }
}

public class RoleShortViewModel
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Desc { get; private set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Role, RoleShortViewModel>();
            CreateMap<CompanyRole, RoleShortViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc));
            CreateMap<AgentRole, RoleShortViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc));
            CreateMap<BranchRole, RoleShortViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc));
        }
    }
}
