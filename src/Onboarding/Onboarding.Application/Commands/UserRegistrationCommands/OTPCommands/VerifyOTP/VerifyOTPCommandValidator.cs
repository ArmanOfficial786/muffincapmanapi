namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public class VerifyOTPCommandValidator : AbstractValidator<VerifyOTPCommand>
{
    public VerifyOTPCommandValidator()
    {
        _ = RuleFor(x => x.otp).NotEmpty().Length(4);
    }
}
