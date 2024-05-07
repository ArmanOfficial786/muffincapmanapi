namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;

public class CreatePersonOccupationCommandValidator : AbstractValidator<CreatePersonOccupationCommand>
{
    public CreatePersonOccupationCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull();
    }
}
public class PersonOccupationModelValidator : AbstractValidator<PersonOccupationModel>
{
    public PersonOccupationModelValidator()
    {
        RuleFor(x => x.OccupationTypeId).NotEmpty();
    }
}
