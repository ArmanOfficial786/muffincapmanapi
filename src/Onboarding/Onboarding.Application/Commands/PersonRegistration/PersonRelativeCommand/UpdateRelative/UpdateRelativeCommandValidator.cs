namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.UpdateRelative;
public class UpdateRelativeCommandValidator : AbstractValidator<UpdateRelativeCommand>
{
    public UpdateRelativeCommandValidator()
    {

        _ = RuleFor(x => x.SubmissionNo)
            .NotNull().NotEmpty();
        _ = RuleForEach(x => x.Relatives).SetValidator(new UpdateRelativePersonModelValidator());
    }
}
public class UpdateRelativePersonModelValidator : AbstractValidator<UpdatepersonModel>
{
    public UpdateRelativePersonModelValidator()
    {
        _ = RuleFor(x => x.Person).SetValidator(new UpdatepersonVMValidator());
    }
}
public class UpdatepersonVMValidator : AbstractValidator<RelativeCommandViewModel>
{
    public UpdatepersonVMValidator()
    {
        _ = RuleFor(x => x.FirstName).NotEmpty()
            .MaximumLength(30);
        _ = RuleFor(x => x.MiddleName)
            .MaximumLength(30);
        _ = RuleFor(x => x.LastName).NotEmpty()
            .MaximumLength(30);
    }
}

