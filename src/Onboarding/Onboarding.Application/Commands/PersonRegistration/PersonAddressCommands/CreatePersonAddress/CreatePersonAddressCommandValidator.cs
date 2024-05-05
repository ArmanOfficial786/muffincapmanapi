namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
public class CreatePersonAddressCommandValidator : AbstractValidator<CreatePersonAddressCommand>
{
    public CreatePersonAddressCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotEmpty();
    }
}
