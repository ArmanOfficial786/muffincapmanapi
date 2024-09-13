namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;

public class CreatePersonOccupationCommandValidator : AbstractValidator<CreatePersonOccupationCommand>
{
    public CreatePersonOccupationCommandValidator()
    {
        _ = RuleForEach(x => x.Occupations).NotEmpty();
        _ = RuleForEach(x => x.Occupations).SetValidator(new PersonOccupationModelValidator());
    }
}
public class PersonOccupationModelValidator : AbstractValidator<PersonOccupationModel>
{
    public PersonOccupationModelValidator()
    {
        _ = RuleFor(x => x.AnnualIncome).NotNull();
    }
}
