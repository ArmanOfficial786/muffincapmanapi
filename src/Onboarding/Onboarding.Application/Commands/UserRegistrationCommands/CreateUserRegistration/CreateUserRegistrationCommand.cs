namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public record CreateUserRegistrationCommand : IRequest<Response<UserRegistrationViewModel>>
{
    public string Boid { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType? OtpType { get; set; }
    public string? OtpContact { get; set; }
    // public int? ReferrerTypeId { get; set; }

    public CreateUserRegistrationCommand(string boid, OtpType otpType, string otpContact, int referrerTypeId)
    {
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        ReferrerTypeId = referrerTypeId;
    }
}
