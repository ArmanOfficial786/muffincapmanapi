namespace Onboarding.Application.Queries.Institution.InstitutionContactPerson;
public record InstitutionContactPersonByInstIdQuery(Guid InsitutionId) : IRequest<Response<List<InstitutionContactPersonViewModel>>>;
