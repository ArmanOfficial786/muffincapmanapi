namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.UpdateRelative;
public class UpdateRelativeCommandValidator : AbstractValidator<UpdateRelativeCommand>
{
    public UpdateRelativeCommandValidator()
    {

        RuleFor(x => x.SubmissionNo)
            .NotNull().NotEmpty();
        RuleForEach(x => x.Relatives).SetValidator(new UpdateRelativePersonModelValidator());
    }
}
public class UpdateRelativePersonModelValidator : AbstractValidator<UpdatepersonModel>
{
    public UpdateRelativePersonModelValidator()
    {
        RuleFor(x => x.Person).SetValidator(new UpdatepersonVMValidator());
    }
}
public class UpdatepersonVMValidator : AbstractValidator<RelativeCommandViewModel>
{
    public UpdatepersonVMValidator()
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

