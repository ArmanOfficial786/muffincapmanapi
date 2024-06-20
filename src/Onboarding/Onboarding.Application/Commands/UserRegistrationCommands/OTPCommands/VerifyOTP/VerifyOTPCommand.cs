namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.VerifyOTP;
public record VerifyOTPCommand(string otp, Guid regId) : IRequest<Response<UserRegistrationQueryViewModel>>;
