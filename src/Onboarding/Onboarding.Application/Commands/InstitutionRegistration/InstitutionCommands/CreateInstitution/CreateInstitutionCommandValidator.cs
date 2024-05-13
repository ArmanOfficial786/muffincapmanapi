namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.CreateInstitution;
public class CreateInstitutionCommandValidator : AbstractValidator<CreateInstitutionCommand>
{
    public CreateInstitutionCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull();
        RuleFor(x => x.Name)
            .MaximumLength(500);
        RuleFor(x => x.Boid)
            .MaximumLength(16);
        RuleFor(x => x.TelNo)
            .MaximumLength(25);
        RuleFor(x => x.Pan)
            .Length(9);

    }
}

