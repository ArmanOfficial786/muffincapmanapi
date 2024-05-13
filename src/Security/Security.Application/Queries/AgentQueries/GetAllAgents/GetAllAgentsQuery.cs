namespace Security.Application.Queries.AgentQueries.GetAllAgents;
public class GetAllAgentsQuery : FilterDTO, IRequest<Response<PaginatedData<AgentViewModel>>>;
