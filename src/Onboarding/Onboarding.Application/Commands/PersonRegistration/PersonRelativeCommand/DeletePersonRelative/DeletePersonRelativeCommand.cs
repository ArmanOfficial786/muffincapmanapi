namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.DeletePersonRelative;
public record DeletePersonRelativeCommand(long SubmissionNo, Guid Id) : IRequest<Response<string>>;
