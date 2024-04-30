namespace Security.Application.Queries.BranchQueries.GetBranchById;
public record GetBranchByIdQuery(int Id) : IRequest<Response<BranchViewModel>>;
