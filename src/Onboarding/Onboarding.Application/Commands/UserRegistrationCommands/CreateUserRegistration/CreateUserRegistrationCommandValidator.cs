namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandValidator : AbstractValidator<CreateUserRegistrationCommand>
{

    public CreateUserRegistrationCommandValidator()
    {
        //RuleFor(x => x.OtpContact).NotNull();
        RuleFor(x => x.OtpContact).MaximumLength(320);
        RuleFor(x => x.Boid).NotEmpty().Length(16);
    }
}
