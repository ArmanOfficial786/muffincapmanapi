namespace Security.Application.Queries.BranchRoleQueries.GetAllBranchRoles;
public record GetAllBranchRolesQuery : IRequest<Response<List<RoleShortViewModel>>>;
