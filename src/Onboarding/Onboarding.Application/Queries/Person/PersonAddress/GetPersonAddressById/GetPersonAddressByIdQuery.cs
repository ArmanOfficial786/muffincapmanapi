namespace Onboarding.Application.Queries.Person.PersonAddress.GetPersonAddressById;
public record GetPersonAddressByIdQuery(Guid Id) : IRequest<Response<PersonQueryViewModel>>;
