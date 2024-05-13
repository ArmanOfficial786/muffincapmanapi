namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public class GetAllBranchesQuery : FilterDTO, IRequest<Response<PaginatedData<BranchListViewModel>>>;
