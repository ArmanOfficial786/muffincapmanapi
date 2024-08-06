using AutoMapper;
using Appl = Security.Domain.Entities.Application;

namespace Security.Application.ViewModels;
public class ApplicationViewModel
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Desc { get; private set; }
    public List<ModuleViewModule>? Modules { get; private set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Appl, ApplicationViewModel>();
        }
    }
}

public class ModuleViewModule
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Description { get; private set; }
    public List<ModulePermissionViewModel>? ModulePermissions { get; private set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Module, ModuleViewModule>();
        }
    }
}
