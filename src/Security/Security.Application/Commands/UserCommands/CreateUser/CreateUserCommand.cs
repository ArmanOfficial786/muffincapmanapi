using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.UserCommands.CreateUser;
public class CreateUserCommand : IRequest<Response<UserViewModel>>
{
    public string UserName { get; private set; }
    public string FirstName { get; private set; }
    public string? MiddleName { get; private set; }
    public string LastName { get; private set; }
    public string Contact { get; private set; }
    public string Password { get; private set; }
    public string Email { get; private set; }
    public List<string> Roles { get; private set; } = new();
    public int Branch { get; private set; }

    public CreateUserCommand(
        string userName,
        string password,
        string firstName,
        string middleName,
        string lastName,
        string contact,
        string email
    )
    {
        UserName = userName;
        Password = password;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Contact = contact;
        Email = email;
    }
}
