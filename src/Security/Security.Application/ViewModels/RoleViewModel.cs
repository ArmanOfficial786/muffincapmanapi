using AutoMapper;
using Security.Domain.Entities;

namespace Security.Application.ViewModels;
public class RoleViewModel
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Desc { get; init; }

#pragma warning disable CS8618
    public RoleViewModel()
    {
    }

    public RoleViewModel(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Role, RoleViewModel>();
        }
    }

}
