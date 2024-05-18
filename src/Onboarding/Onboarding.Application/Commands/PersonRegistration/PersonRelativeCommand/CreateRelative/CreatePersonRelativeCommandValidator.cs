namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;
public class CreatePersonRelativeCommandValidator : AbstractValidator<CreatePersonRelativeCommand>
{
    public CreatePersonRelativeCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull();
    }
}

