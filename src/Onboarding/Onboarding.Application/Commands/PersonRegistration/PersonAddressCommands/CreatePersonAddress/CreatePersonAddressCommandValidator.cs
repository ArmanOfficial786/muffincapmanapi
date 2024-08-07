namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
public class CreatePersonAddressCommandValidator : AbstractValidator<CreatePersonAddressCommand>
{
    public CreatePersonAddressCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo).NotEmpty();
        _ = RuleFor(x => x.Address).NotEmpty();
        _ = RuleForEach(x => x.Address).SetValidator(new PersonAddressModelValidator());
    }
}

public class PersonAddressModelValidator : AbstractValidator<PersonAddressModel>
{
    public PersonAddressModelValidator()
    {
        _ = RuleFor(x => x.CountryCode).NotNull().NotEmpty();

        _ = RuleFor(x => x.CountryCode).Equal("NP").NotNull().DependentRules(() =>
        {
            _ = RuleFor(x => x.ProvinceId).NotEqual(0).WithMessage("Province is required!!");
            _ = RuleFor(x => x.MunicipalityId).NotEqual(0).WithMessage("Municipality is required!!");

        }).When(x => x.CountryCode == "NP");
        _ = RuleFor(x => x.StateName).MaximumLength(50);
        _ = RuleFor(x => x.City).MaximumLength(50);
        _ = RuleFor(x => x.AddressLine1).NotEmpty().MaximumLength(250);
        _ = RuleFor(x => x.AddressLine2).MaximumLength(250);
    }
}

