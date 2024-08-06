namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;
public class GenerateOTPCommandValidator : AbstractValidator<GenerateOTPCommand>
{
    public GenerateOTPCommandValidator()
    {
        _ = RuleFor(x => x.UserId).NotNull();
        _ = RuleFor(x => x.OtpType).NotNull();
        _ = RuleFor(x => x.OtpContact).EmailAddress().When(x => x.OtpType == OtpType.Email);
    }
}
