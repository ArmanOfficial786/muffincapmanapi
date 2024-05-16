namespace Security.Application.Commands.UserCommands.CreateUser;
public record CreateUserCommand(
    string UserName,
    string FirstName,
    string? MiddleName,
    string LastName,
    string Contact,
    string Email,
    List<Guid> Roles,
    List<Guid> ModulePermissions
) : IRequest<Response<UserViewModel>>;
