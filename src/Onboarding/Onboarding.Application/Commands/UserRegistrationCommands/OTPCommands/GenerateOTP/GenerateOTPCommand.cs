namespace Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;
public record GenerateOTPCommand : IRequest<Response<string>>
{
    public Guid UserId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType? OtpType { get; set; }
    public string OtpContact { get; set; }
    public GenerateOTPCommand(Guid userId, OtpType? otpType, string otpContact)
    {
        UserId = userId;
        OtpType = otpType;
        OtpContact = otpContact;
    }
}
