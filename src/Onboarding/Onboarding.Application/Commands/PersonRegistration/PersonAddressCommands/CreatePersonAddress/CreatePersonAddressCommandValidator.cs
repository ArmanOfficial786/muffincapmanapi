namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
public class CreatePersonAddressCommandValidator : AbstractValidator<CreatePersonAddressCommand>
{
    public CreatePersonAddressCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotEmpty();
    }
}

public class PersonAddressModelValidator : AbstractValidator<PersonAddressModel>
{
    public PersonAddressModelValidator()
    {
        RuleFor(x => x.CountryId).NotNull();
        RuleFor(x => x.StateName).MaximumLength(50);
        RuleFor(x => x.City).MaximumLength(50);
        RuleFor(x => x.AddressLine1).MaximumLength(250);
        RuleFor(x => x.AddressLine2).MaximumLength(250);
    }
}

