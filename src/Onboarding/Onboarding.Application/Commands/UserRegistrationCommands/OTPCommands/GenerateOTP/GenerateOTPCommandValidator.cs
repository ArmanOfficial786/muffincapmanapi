namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;
public class GenerateOTPCommandValidator : AbstractValidator<GenerateOTPCommand>
{
    public GenerateOTPCommandValidator()
    { 
        RuleFor(x => x.UserId).NotNull();
        //RuleFor(x => x.OtpType == OtpType.Email).NotEqual().DependentRules(() =>
        //{
        //    RuleFor(x => x.OtpContact).EmailAddress();
        //});
    }
}
