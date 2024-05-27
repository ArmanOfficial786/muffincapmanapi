namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.CreateInstitutionPersonInfo;
public class CreateInstitutionPersonInfoCommandValidator : AbstractValidator<CreateInstitutionContactPersonInfoCommand>
{
    public CreateInstitutionPersonInfoCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull().NotEmpty();
        RuleForEach(x => x.Persons).NotEmpty();
        RuleForEach(x => x.Persons).SetValidator(new InstitutionPersonModelValidator());
    }

}

public class InstitutionPersonModelValidator : AbstractValidator<InstitutionPersonModel>
{
    public InstitutionPersonModelValidator()
    {
        RuleFor(x => x.InstitutionDesignation)
            .NotNull().NotEmpty();
        RuleFor(x => x.Person).SetValidator(new personModelValidator());
    }
}

public class personModelValidator : AbstractValidator<PersonViewModel>
{
    public personModelValidator()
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
