using AutoMapper;

namespace Security.Application.ViewModels;
public class ModuleViewModel
{
    public Guid Id { get; private set; }
    public Guid AppId { get; private set; }
    public string? AppName { get; private set; }
    public string? Name { get; private set; }
    public string? Description { get; private set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Module, ModuleViewModel>()
                .ForMember(x => x.AppId, vm => vm.MapFrom(prop => prop.Application.Id))
                .ForMember(x => x.AppName, vm => vm.MapFrom(prop => prop.Application.Name));
        }
    }
}
