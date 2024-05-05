namespace Security.Application.Commands.UserCommands.DeleteUser;
public record DeleteUserCommand(Guid Id) : IRequest<Response<string>>;
