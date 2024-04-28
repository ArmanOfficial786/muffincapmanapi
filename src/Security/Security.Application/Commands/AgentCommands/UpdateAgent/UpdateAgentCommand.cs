namespace Security.Application.Commands.AgentCommands.UpdateAgent;
public record UpdateAgentCommand(
    int Id,
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    string Pan,
    string RegNo,
    bool IsParent,
    Guid RoleId
) : IRequest<Response<AgentViewModel>>;

