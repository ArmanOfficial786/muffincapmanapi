namespace Security.Application.Commands.BranchCommands.CreateBranch;
public record CreateBranchCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    int AgentId,
    Guid? RoleId
) : IRequest<Response<BranchViewModel>>;
