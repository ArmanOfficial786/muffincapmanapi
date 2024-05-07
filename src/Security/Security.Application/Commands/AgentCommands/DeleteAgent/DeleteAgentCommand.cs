namespace Security.Application.Commands.AgentCommands.DeleteAgent;
public record DeleteAgentCommand(Guid Id) : IRequest<Response<string>>;
