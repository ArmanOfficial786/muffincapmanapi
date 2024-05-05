namespace Security.Application.Commands.BranchCommands.UpdateBranch;
public record UpdateBranchCommand(
    Guid Id,
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    Guid Agent,
    Guid AgentRole
) : IRequest<Response<BranchViewModel>>;
