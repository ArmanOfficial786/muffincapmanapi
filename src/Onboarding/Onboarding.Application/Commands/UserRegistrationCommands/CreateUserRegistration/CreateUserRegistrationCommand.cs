namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public record CreateUserRegistrationCommand : IRequest<Response<UserRegistrationQueryViewModel>>
{
    public string Boid { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType? OtpType { get; set; }
    public string OtpContact { get; set; }
    public string? ReferralCode { get; set; }

    public CreateUserRegistrationCommand(string boid, OtpType otpType, string otpContact, string? referralCode)
    {
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        ReferralCode = referralCode;
    }
#pragma warning disable CS8618
    public CreateUserRegistrationCommand() { }
}
