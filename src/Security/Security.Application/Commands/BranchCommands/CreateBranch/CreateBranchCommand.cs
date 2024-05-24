namespace Security.Application.Commands.BranchCommands.CreateBranch;
public record CreateBranchCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    Guid? AgentRole
) : IRequest<Response<BranchViewModel>>;
