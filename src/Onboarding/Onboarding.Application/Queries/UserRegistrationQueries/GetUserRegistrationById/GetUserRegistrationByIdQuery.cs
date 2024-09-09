namespace Onboarding.Application.Queries.UserRegistrationQueries.GetUserRegistrationById;
public record GetUserRegistrationByIdQuery(Guid Id) : IRequest<Response<UserRegistrationQueryViewModel>>;
