namespace Security.Application.Queries.AgentQueries.GetAllAgents;
public record GetAllAgentsQuery : FilterDTO, IRequest<Response<PaginatedData<AgentViewModel>>>;
