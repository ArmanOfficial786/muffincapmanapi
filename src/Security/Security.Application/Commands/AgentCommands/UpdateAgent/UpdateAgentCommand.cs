namespace Security.Application.Commands.AgentCommands.UpdateAgent;
public record UpdateAgentCommand(
    Guid Id,
    string EngName,
    string NepName,
    string EngAddress,
    string NepAddress,
    string Pan,
    string RegNo,
    string? ReferralCode,
    Guid? RoleId
) : IRequest<Response<AgentViewModel>>;
