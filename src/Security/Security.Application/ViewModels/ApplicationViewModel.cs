using AutoMapper;
using Appl = Security.Domain.Entities.Application;

namespace Security.Application.ViewModels;
public class ApplicationViewModel
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Appl, ApplicationViewModel>();
        }
    }
}
