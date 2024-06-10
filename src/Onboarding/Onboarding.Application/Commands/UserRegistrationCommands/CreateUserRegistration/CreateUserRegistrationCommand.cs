namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public record CreateUserRegistrationCommand : IRequest<Response<UserRegistrationQueryViewModel>>
{
    public string Boid { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType? OtpType { get; set; }
    public string? OtpContact { get; set; }
    public Guid SchemeId { get; set; }
    public string? ReferralCode { get; set; }

    public CreateUserRegistrationCommand(string boid, OtpType otpType, string otpContact, Guid schemeId, string? referralCode)
    {
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        SchemeId = schemeId;
        ReferralCode = referralCode;
    }
#pragma warning disable CS8618
    public CreateUserRegistrationCommand() { }
}
