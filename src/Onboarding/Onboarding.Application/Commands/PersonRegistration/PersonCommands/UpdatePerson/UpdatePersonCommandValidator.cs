namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.UpdatePerson;
public class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotNull();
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
