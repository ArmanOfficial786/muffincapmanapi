namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public record GetAllBranchesQuery : IRequest<Response<List<BranchShortViewModel>>>;
