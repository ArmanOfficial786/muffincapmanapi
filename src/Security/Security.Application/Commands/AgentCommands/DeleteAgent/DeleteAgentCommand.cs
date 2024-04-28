namespace Security.Application.Commands.AgentCommands.DeleteAgent;
public record DeleteAgentCommand(int Id) : IRequest<Response<string>>;
