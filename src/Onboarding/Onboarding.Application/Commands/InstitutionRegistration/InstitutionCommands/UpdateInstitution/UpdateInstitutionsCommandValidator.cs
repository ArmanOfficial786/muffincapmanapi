namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.UpdateInstitution;
public class UpdateInstitutionsCommandValidator : AbstractValidator<UpdateInstitutionCommand>
{
    public UpdateInstitutionsCommandValidator()
    {
        RuleFor(x => x.Id).NotNull();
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

