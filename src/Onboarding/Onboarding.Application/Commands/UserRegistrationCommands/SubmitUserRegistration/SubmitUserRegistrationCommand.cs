namespace Onboarding.Application.Commands.UserRegistrationCommands.SubmitUserRegistration;
public record SubmitUserRegistrationCommand(long submissionNo) : IRequest<Response<UserRegistrationQueryViewModel>>;
