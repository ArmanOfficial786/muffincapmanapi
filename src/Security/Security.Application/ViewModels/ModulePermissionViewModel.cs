using System.Text.Json.Serialization;
using AutoMapper;

namespace Security.Application.ViewModels;
public class ModulePermissionViewModel
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Permission Permission { get; init; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<RoleModulePermission, ModulePermissionViewModel>()
                .ForMember(x => x.Id, options => options.MapFrom(prop => prop.ModulePermissionId))
                .ForMember(x => x.Permission, options => options.MapFrom(prop => prop.ModulePermission.Permission));

            _ = CreateMap<ModulePermission, ModulePermissionViewModel>();

            _ = CreateMap<UserModulePermission, ModulePermissionViewModel>()
                .ForMember(x => x.Id, options => options.MapFrom(prop => prop.ModulePermissionId))
                .ForMember(x => x.Permission, options => options.MapFrom(prop => prop.ModulePermission.Permission))
                .ForMember(x => x.Name, options => options.MapFrom(prop => prop.ModulePermission.Module.Name));
        }
    }
}
