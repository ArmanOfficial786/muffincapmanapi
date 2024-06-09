namespace Onboarding.Application.Commands.UserRegistrationCommands.SubmitUserRegistration;
public record SubmitUserRegistrationCommand(long SubmissionNo) : IRequest<Response<UserRegistrationQueryViewModel>>;
