namespace Security.Application.Queries.RoleQueries.GetAllRoles;
public record GetAllRolesQuery : IRequest<Response<List<RoleViewModel>>>;
