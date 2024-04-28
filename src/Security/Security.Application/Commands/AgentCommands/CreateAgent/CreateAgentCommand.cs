namespace Security.Application.Commands.AgentCommands.CreateAgent;

public record CreateAgentCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    string Pan,
    string RegNo,
    bool IsParent,
    Guid RoleId
) : IRequest<Response<AgentViewModel>>;
