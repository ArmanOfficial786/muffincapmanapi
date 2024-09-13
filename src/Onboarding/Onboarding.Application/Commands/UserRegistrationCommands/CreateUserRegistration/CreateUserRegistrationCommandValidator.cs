namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandValidator : AbstractValidator<CreateUserRegistrationCommand>
{

    public CreateUserRegistrationCommandValidator()
    {
        //RuleFor(x => x.OtpContact).NotNull();
        _ = RuleFor(x => x.OtpContact).MaximumLength(320);
        _ = RuleFor(x => x.Boid).NotEmpty().Length(16);
    }
}
