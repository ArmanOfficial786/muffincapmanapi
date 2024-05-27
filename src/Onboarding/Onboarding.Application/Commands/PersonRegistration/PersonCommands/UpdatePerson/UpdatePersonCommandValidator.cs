namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.UpdatePerson;
public class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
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
