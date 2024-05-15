namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public record GetAllBranchesQuery : FilterDTO, IRequest<Response<PaginatedData<BranchListViewModel>>>;
