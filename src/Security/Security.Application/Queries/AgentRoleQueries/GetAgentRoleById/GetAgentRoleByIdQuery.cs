namespace Security.Application.Queries.AgentRoleQueries.GetAgentRoleById;
public record GetAgentRoleByIdQuery(Guid id) : IRequest<Response<RoleViewModel>>;
