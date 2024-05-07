namespace Security.Application.Queries.BranchRoleQueries.GetBranchRoleById;
public record GetBranchRoleByIdQuery(Guid id) : IRequest<Response<RoleViewModel>>;
