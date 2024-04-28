using AutoMapper;
using Security.Domain.Entities;

namespace Security.Application.ViewModels;

public record UserViewModel
{
    public Guid Id { get; private set; }
    public string UserName { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }

    public UserViewModel(Guid id, string userName, string fullName, string email)
    {
        Id = id;
        UserName = userName;
        FullName = fullName;
        Email = email;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<User, UserViewModel>();
        }
    }
}
