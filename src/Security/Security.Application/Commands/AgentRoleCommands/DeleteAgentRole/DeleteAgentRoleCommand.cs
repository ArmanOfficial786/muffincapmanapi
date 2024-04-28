namespace Security.Application.Commands.AgentRoleCommands.DeleteAgentRole;
public record DeleteAgentRoleCommand(Guid id) : IRequest<Response<string>>;
