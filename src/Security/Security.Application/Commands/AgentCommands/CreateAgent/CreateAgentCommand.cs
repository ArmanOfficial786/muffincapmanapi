namespace Security.Application.Commands.AgentCommands.CreateAgent;

public record CreateAgentCommand(
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    string Pan,
    string RegNo,
    string? ReferralCode,
    Guid? RoleId
) : IRequest<Response<AgentViewModel>>;
