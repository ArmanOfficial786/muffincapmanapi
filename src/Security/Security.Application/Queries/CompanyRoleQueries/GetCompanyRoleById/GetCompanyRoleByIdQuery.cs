namespace Security.Application.Queries.CompanyRoleQueries.GetCompanyRoleById;
public record GetCompanyRoleByIdQuery(Guid id) : IRequest<Response<RoleViewModel>>;
