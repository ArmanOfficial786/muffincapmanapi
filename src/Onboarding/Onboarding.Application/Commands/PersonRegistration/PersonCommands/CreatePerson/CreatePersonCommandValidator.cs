namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;
public class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty()
            .MaximumLength(30);
        RuleFor(x => x.MiddleName)
            .MaximumLength(30);
        RuleFor(x => x.LastName).NotEmpty()
            .MaximumLength(30);
        RuleFor(x => x.Boid).NotEmpty()
            .MaximumLength(16);
    }
}
