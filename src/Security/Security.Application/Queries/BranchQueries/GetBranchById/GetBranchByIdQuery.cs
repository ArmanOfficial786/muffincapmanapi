namespace Security.Application.Queries.BranchQueries.GetBranchById;
public record GetBranchByIdQuery(Guid Id) : IRequest<Response<BranchViewModel>>;
