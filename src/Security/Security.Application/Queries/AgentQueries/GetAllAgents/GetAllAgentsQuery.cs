namespace Security.Application.Queries.AgentQueries.GetAllAgents;
public record GetAllAgentsQuery : IRequest<Response<List<AgentViewModel>>>;
