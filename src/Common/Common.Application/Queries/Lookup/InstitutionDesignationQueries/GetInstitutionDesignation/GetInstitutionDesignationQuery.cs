namespace Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignation;

public record GetInstitutionDesignationQuery : IRequest<Response<List<InstitutionDesignationViewModel>>>;
