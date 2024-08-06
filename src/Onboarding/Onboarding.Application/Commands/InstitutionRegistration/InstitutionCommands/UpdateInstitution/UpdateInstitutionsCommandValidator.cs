namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.UpdateInstitution;
public class UpdateInstitutionsCommandValidator : AbstractValidator<UpdateInstitutionCommand>
{
    public UpdateInstitutionsCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotNull();
        _ = RuleFor(x => x.SubmissionNo)
            .NotNull();
        _ = RuleFor(x => x.Name)
            .MaximumLength(500);
        _ = RuleFor(x => x.Boid)
            .Length(16);
        _ = RuleFor(x => x.TelNo)
            .MaximumLength(25);
        _ = RuleFor(x => x.Pan)
            .Length(9);

    }
}

