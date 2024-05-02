namespace Security.Application.Queries.AgentQueries.GetAgentById;
public record GetAgentByIdQuery(int Id) : IRequest<Response<AgentViewModel>>;
