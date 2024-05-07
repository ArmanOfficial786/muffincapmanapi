namespace Security.Application.Commands.BranchCommands.CreateBranch;
public record CreateBranchCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    Guid? AgentId,
    Guid? RoleId
) : IRequest<Response<BranchViewModel>>;
