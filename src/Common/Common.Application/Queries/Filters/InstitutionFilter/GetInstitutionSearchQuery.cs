namespace Common.Application.Queries.Filters.InstitutionFilter;
public record GetInstitutionSearchQuery : FilterDTO, IRequest<Response<List<InstitutionQueryViewModel>>>;
