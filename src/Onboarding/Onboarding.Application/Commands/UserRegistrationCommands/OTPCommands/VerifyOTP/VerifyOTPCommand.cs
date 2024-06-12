namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public record VerifyOTPCommand(string otp) : IRequest<Response<UserRegistrationQueryViewModel>>;
