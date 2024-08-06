namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.CreateInstitutionPersonInfo;
public class CreateInstitutionPersonInfoCommandValidator : AbstractValidator<CreateInstitutionContactPersonInfoCommand>
{
    public CreateInstitutionPersonInfoCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo)
            .NotNull().NotEmpty();
        _ = RuleForEach(x => x.Persons).NotEmpty();
        _ = RuleForEach(x => x.Persons).SetValidator(new InstitutionPersonModelValidator());
    }

}

public class InstitutionPersonModelValidator : AbstractValidator<InstitutionPersonModel>
{
    public InstitutionPersonModelValidator()
    {
        _ = RuleFor(x => x.InstitutionDesignation)
            .NotNull().NotEmpty();
        _ = RuleFor(x => x.Person).SetValidator(new personModelValidator());
    }
}

public class personModelValidator : AbstractValidator<PersonViewModel>
{
    public personModelValidator()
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
