using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationTypeById;
public record GetRelationTypeByIdQuery(Guid id) : IRequest<Response<List<LookupViewModel>>>;
