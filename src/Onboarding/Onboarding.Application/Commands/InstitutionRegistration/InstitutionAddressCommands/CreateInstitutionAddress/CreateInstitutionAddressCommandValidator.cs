namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.CreateInstitutionAddress;
public class CreateInstitutionAddressCommandValidator : AbstractValidator<CreateInstitutionAddressCommand>
{
    public CreateInstitutionAddressCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull().NotEmpty();
        RuleFor(x => x.Address).NotEmpty();
        RuleForEach(x => x.Address).SetValidator(new InstitutionAddressModelValidator());
    }
}

public class InstitutionAddressModelValidator : AbstractValidator<AddressViewModel>
{
    public InstitutionAddressModelValidator()
    {
        RuleFor(x => x.CountryId).NotNull().NotEmpty();
        //RuleFor(x => x.CountryId == 147).NotNull().DependentRules(() =>
        //{
        //    RuleFor(x => x.ProvinceId).NotEqual(0).WithMessage("Province is required!!");
        //    RuleFor(x => x.MunicipalityId).NotEqual(0).WithMessage("Municipality is required!!");

        //});
        RuleFor(x => x.StateName).MaximumLength(50);
        RuleFor(x => x.City).MaximumLength(50);
        RuleFor(x => x.AddressLine1).MaximumLength(250);
        RuleFor(x => x.AddressLine2).MaximumLength(250);
    }
}
