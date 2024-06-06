namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.UpdatePersonAddress;
public class UpdatePersonAddressCommandValidator : AbstractValidator<UpdatePersonAddressCommand>
{
    public UpdatePersonAddressCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotEmpty().NotNull();
        RuleForEach(x => x.Address).SetValidator(new UpdatePersonAddressModelValidator());
    }
}

public class UpdatePersonAddressModelValidator : AbstractValidator<UpdatePersonAddressModel>
{
    public UpdatePersonAddressModelValidator()
    {
        RuleFor(x => x.CountryCode).NotNull().NotEmpty();
        RuleFor(x => x.CountryCode).Equal("NP").NotNull().DependentRules(() =>
        {
            RuleFor(x => x.ProvinceId).NotEqual(0).WithMessage("Province is required!!");
            RuleFor(x => x.MunicipalityId).NotEqual(0).WithMessage("Municipality is required!!");

        }).When(x => x.CountryCode == "NP");
        RuleFor(x => x.StateName).MaximumLength(50);
        RuleFor(x => x.City).MaximumLength(50);
        RuleFor(x => x.AddressLine1).MaximumLength(250);
        RuleFor(x => x.AddressLine2).MaximumLength(250);
    }
}
