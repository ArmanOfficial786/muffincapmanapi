using AutoMapper;
using Security.Domain.Entities;

namespace Security.Application.ViewModels;
public record RoleVM
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Desc { get; init; }

    public RoleVM(string name, string desc)
    {
        Name = name;
        Desc = desc;
    }

    private class Mapping : Profile
    {
        public Mapping() 
        {
            CreateMap<Role,  RoleVM>();
        }
    }

}
