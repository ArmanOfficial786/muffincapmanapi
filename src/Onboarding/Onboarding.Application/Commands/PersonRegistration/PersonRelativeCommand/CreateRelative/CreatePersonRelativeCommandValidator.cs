namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;
public class CreatePersonRelativeCommandValidator : AbstractValidator<CreatePersonRelativeCommand>
{
    public CreatePersonRelativeCommandValidator()
    {
        RuleFor(x => x.SubmissionNo)
            .NotNull().NotEmpty();
        RuleForEach(x => x.Relatives).SetValidator(new RelativePersonModelValidator());
    }
}

public class RelativePersonModelValidator : AbstractValidator<personModel>
{
    public RelativePersonModelValidator()
    {
        RuleFor(x => x.Person).SetValidator(new personVMValidator());
    }
}
public class personVMValidator : AbstractValidator<PersonViewModel>
{
    public personVMValidator()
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

