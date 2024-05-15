namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public record CreateUserRegistrationCommand : IRequest<Response<List<UserRegistrationQueryViewModel>>>
{
    public string Boid { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType? OtpType { get; set; }
    public string? OtpContact { get; set; } 

    public CreateUserRegistrationCommand(string boid, OtpType otpType, string otpContact)
    {
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact; 
    }
#pragma warning disable CS8618
    public CreateUserRegistrationCommand() { }
}
