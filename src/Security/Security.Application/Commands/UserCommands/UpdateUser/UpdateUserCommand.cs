namespace Security.Application.Commands.UserCommands.UpdateUser;
public record UpdateUserCommand(
    Guid Id,
    string UserName,
    string FirstName,
    string? MiddleName,
    string LastName,
    string Contact,
    string Email,
    List<Guid> Roles,
    List<Guid> ModulePermissions
) : IRequest<Response<UserViewModel>>;
