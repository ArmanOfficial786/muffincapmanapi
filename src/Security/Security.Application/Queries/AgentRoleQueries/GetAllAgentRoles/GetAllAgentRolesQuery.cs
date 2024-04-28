namespace Security.Application.Queries.AgentRoleQueries.GetAllRoles;
public record GetAllAgentRolesQuery : IRequest<Response<List<RoleShortViewModel>>>;
