using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.OccupationTypeQueries.GetOccupationType;
public record GetOccupationTypeQuery : IRequest<Response<List<LookupViewModel>>>;
