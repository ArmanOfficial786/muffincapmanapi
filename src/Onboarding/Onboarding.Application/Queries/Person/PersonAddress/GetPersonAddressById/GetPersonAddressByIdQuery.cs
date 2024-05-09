namespace Onboarding.Application.Queries.Person.PersonAddress.GetPersonAddressById;
public record GetPersonAddressByIdQuery(long submissionNo) : IRequest<Response<PersonQueryViewModel>>;
