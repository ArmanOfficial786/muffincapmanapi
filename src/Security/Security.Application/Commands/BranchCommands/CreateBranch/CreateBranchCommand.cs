namespace Security.Application.Commands.BranchCommands.CreateBranch;
public record CreateBranchCommand(
    int Id,
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    int AgentId,
    bool IsParent
) : IRequest<Response<BranchViewModel>>;
