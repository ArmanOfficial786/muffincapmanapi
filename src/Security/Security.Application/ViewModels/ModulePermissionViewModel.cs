using System.Text.Json.Serialization;
using AutoMapper;

namespace Security.Application.ViewModels;
public class ModulePermissionViewModel
{
    public Guid Id { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Permission Permission { get; init; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<RoleModulePermission, ModulePermissionViewModel>()
                .ForMember(x => x.Id, vm => vm.MapFrom(prop => prop.ModulePermission.Id))
                .ForMember(x => x.Permission, vm => vm.MapFrom(prop => prop.ModulePermission.Permission));

            CreateMap<ModulePermission, ModulePermissionViewModel>();
        }
    }
}
