namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;
public class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator()
    {
        _ = RuleFor(x => x.FirstName).NotEmpty()
            .MaximumLength(30);
        _ = RuleFor(x => x.MiddleName)
            .MaximumLength(30);
        _ = RuleFor(x => x.LastName).NotEmpty()
            .MaximumLength(30);
        _ = RuleFor(x => x.Boid).NotEmpty()
            .Length(16);
    }
}
