namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public class VerifyOTPCommandValidator : AbstractValidator<VerifyOTPCommand>
{
    public VerifyOTPCommandValidator()
    {
        RuleFor(x => x.otp).NotEmpty().Length(4);
    }
}
