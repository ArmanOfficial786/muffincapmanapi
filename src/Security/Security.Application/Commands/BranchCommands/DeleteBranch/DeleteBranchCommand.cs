namespace Security.Application.Commands.BranchCommands.DeleteBranch;
public record DeleteBranchCommand(Guid Id) : IRequest<Response<string>>;
