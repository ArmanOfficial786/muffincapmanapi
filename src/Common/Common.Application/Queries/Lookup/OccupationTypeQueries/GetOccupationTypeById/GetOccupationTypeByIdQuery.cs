namespace Common.Application.Queries.Lookup.OccupationTypeQueries.GetOccupationTypeById;
public record GetOccupationTypeByIdQuery(Guid id) : IRequest<Response<List<LookupViewModel>>>;
