namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public record CreateUserRegistrationCommand : IRequest<Response<List<UserRegistrationQueryViewModel>>>
{
    public string Boid { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType? OtpType { get; set; }
    public string? OtpContact { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VerificationStatus VerificationStatus { get; set; }

    public CreateUserRegistrationCommand(string boid, OtpType otpType, string otpContact, VerificationStatus verificationStatus)
    {
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        VerificationStatus = verificationStatus;
    }
#pragma warning disable CS8618
    public CreateUserRegistrationCommand() { }
}
