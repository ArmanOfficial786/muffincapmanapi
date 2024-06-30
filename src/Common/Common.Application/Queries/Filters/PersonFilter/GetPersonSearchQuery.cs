namespace Common.Application.Queries.Filters.PersonFilter;
public record GetPersonSearchQuery : FilterDTO, IRequest<Response<List<PersonQueryViewModel>>>;
