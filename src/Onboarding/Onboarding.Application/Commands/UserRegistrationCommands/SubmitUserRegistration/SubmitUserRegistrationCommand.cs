namespace Onboarding.Application.Commands.UserRegistrationCommands.SubmitUserRegistration;
public record SubmitUserRegistrationCommand(Guid Id) : IRequest<Response<UserRegistrationQueryViewModel>>;
