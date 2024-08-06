namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;
public class CreatePersonRelativeCommandValidator : AbstractValidator<CreatePersonRelativeCommand>
{
    public CreatePersonRelativeCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo)
            .NotNull().NotEmpty();
        _ = RuleForEach(x => x.Relatives).SetValidator(new RelativePersonModelValidator());
    }
}

public class RelativePersonModelValidator : AbstractValidator<personModel>
{
    public RelativePersonModelValidator()
    {
        _ = RuleFor(x => x.Person).SetValidator(new personVMValidator());
    }
}
public class personVMValidator : AbstractValidator<PersonViewModel>
{
    public personVMValidator()
    {
        _ = RuleFor(x => x.FirstName).NotEmpty()
            .MaximumLength(30);
        _ = RuleFor(x => x.MiddleName)
            .MaximumLength(30);
        _ = RuleFor(x => x.LastName).NotEmpty()
            .MaximumLength(30);

    }
}

