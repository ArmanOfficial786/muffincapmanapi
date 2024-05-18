namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.CreateInstitutionPersonInfo;
public class CreateInstitutionPersonInfoCommandValidator : AbstractValidator<CreateInstitutionContactPersonInfoCommand>
{
    public CreateInstitutionPersonInfoCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull();
    }
}

public class InstitutionPersonModelValidator : AbstractValidator<InstitutionPersonModel>
{
    public InstitutionPersonModelValidator()
    {
        RuleFor(x => x.InstitutionDesignation)
            .NotNull();
    }
}
