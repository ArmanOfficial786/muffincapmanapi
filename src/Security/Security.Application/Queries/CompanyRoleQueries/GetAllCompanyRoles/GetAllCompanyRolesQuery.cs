namespace Security.Application.Queries.CompanyRoleQueries.GetAllCompanyRoles;
public record GetAllCompanyRolesQuery : IRequest<Response<List<RoleShortViewModel>>>;
