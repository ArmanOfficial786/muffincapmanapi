namespace Security.Application.Commands.BranchCommands.UpdateBranch;
public record UpdateBranchCommand(
    int Id,
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    int Agent,
    Guid AgentRole
) : IRequest<Response<BranchViewModel>>;
