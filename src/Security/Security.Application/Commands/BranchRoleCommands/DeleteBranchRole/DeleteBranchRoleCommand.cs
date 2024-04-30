namespace Security.Application.Commands.BranchRoleCommands.DeleteBranchRole;
public record DeleteBranchRoleCommand(Guid id) : IRequest<Response<string>>;
