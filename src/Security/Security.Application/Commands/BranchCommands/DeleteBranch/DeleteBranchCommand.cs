namespace Security.Application.Commands.BranchCommands.DeleteBranch;
public record DeleteBranchCommand(int id) : IRequest<Response<string>>;
