namespace Onboarding.Application.Queries.UserRegistrationQueries.GetUserRegistrationById;
public record GetUserRegistrationByIdQuery(long submissionNo) : IRequest<Response<UserRegistrationQueryViewModel>>;
