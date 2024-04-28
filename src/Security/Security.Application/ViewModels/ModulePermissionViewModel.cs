using AutoMapper;
using Security.Domain.Enums;

namespace Security.Application.ViewModels;
public class ModulePermissionViewModel
{
    public string Module { get; init; }
    public Permission Permission { get; init; }
    public ModulePermissionViewModel(string module, Permission permission)
    {
        Module = module;
        Permission = permission;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<ModulePermission, ModulePermissionViewModel>()
                .ForMember(x => x.Module, vm => vm.MapFrom(prop => prop.Module.Name));
        }
    }
}
