using AutoMapper;

namespace Security.Application.ViewModels;
public class RoleViewModel
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Desc { get; init; }
    public List<Guid>? ModulePermissions { get; init; }

#pragma warning disable CS8618
    public RoleViewModel()
    {

    }
#pragma warning restore CS8618

    public RoleViewModel(string name, string desc, List<Guid>? modulePermissions)
    {
        Name = name;
        Desc = desc;
        ModulePermissions = modulePermissions;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Role, RoleViewModel>();
            CreateMap<AgentRole, RoleViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc))
                .ForMember(x => x.ModulePermissions, vm => vm.MapFrom(props => props.Role.RoleModulePermissions.Select(p => p.ModulePermission.Id).ToList()));
            CreateMap<CompanyRole, RoleViewModel>()
                .ForMember(x => x.Name, vm => vm.MapFrom(prop => prop.Role.Name))
                .ForMember(x => x.Desc, vm => vm.MapFrom(prop => prop.Role.Desc));
            //.ForMember(x => x.ModulePermissions, vm => vm.MapFrom(MapModulePermissions));
        }

        private List<ModulePermissionViewModel> MapModulePermissions(AgentRole agentRole, RoleViewModel vm)
        {
            List<ModulePermissionViewModel> result = new();
            if (agentRole != null && agentRole.Role != null && agentRole.Role.RoleModulePermissions.Count > 0)
            {
                foreach (RoleModulePermission permission in agentRole.Role.RoleModulePermissions)
                {
                    result.Add(new ModulePermissionViewModel(permission.ModulePermission?.Module?.Name ?? "", permission.ModulePermission?.Permission ?? Permission.Read));
                }
            }
            return result;
        }

        private List<ModulePermissionViewModel> MapModulePermissions(CompanyRole companyRole, RoleViewModel vm)
        {
            List<ModulePermissionViewModel> result = new();
            if (companyRole != null && companyRole.Role != null && companyRole.Role.RoleModulePermissions.Count > 0)
            {
                foreach (RoleModulePermission permission in companyRole.Role.RoleModulePermissions)
                {
                    result.Add(new ModulePermissionViewModel(permission.ModulePermission?.Module?.Name ?? "", permission.ModulePermission?.Permission ?? Permission.Read));
                }
            }
            return result;
        }
    }
}
