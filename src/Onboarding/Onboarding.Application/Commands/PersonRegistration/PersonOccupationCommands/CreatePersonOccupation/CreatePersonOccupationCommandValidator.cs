namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;

public class CreatePersonOccupationCommandValidator : AbstractValidator<CreatePersonOccupationCommand>
{
    public CreatePersonOccupationCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull().NotEmpty();
        RuleForEach(x => x.Occupations).NotEmpty();
        RuleForEach(x => x.Occupations).SetValidator(new PersonOccupationModelValidator());
    }
}
public class PersonOccupationModelValidator : AbstractValidator<PersonOccupationModel>
{
    public PersonOccupationModelValidator()
    {
        RuleFor(x => x.AnnualIncome).NotNull();
    }
}
