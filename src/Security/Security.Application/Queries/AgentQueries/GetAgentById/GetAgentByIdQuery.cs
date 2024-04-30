namespace Security.Application.Queries.AgentQueries.GetAgentById;
public record GetAgentByIdQuery(Guid Id) : IRequest<Response<AgentViewModel>>;
