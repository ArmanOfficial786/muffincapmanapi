namespace Onboarding.Application.Queries.Person.PersonRelative;
public record GetPersonRelativeByPersonIdQuery(Guid personId) : IRequest<Response<List<RelativeQueryViewModel>>>;
