using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationType;
public record GetRelationTypeQuery : IRequest<Response<List<LookupViewModel>>>;
