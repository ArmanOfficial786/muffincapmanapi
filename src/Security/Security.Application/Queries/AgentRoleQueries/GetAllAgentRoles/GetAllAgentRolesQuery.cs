namespace Security.Application.Queries.AgentRoleQueries.GetAllAgentRoles;
public record GetAllAgentRolesQuery : IRequest<Response<List<RoleShortViewModel>>>;
