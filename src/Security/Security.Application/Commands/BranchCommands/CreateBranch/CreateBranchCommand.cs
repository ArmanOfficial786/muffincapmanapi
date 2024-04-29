namespace Security.Application.Commands.BranchCommands.CreateBranch;
public record CreateBranchCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    int Agent,
    Guid? AgentRole,
    bool IsParent
) : IRequest<Response<BranchViewModel>>;
