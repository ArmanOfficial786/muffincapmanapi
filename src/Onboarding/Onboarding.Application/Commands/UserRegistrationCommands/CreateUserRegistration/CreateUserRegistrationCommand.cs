namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommand:IRequest<Response<UserRegistrationViewModel>>
{
    public long SubmissionNo { get; set; }
    public string Boid { get; set; } = null!;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType OtpType { get; set; }
    public string? OtpContact { get; set; }

    public int? ReferrerTypeId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }
    public virtual InstitutionViewModel? Institution { get; set; }

    public virtual PersonViewModel? Person { get; set; }

    public CreateUserRegistrationCommand(long submissionNo, string boid, OtpType otpType, string otpContact, int referrerTypeId, 
        Status status, InstitutionViewModel institution, PersonViewModel person)
    {
        SubmissionNo = submissionNo;
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        ReferrerTypeId = referrerTypeId;
        Status = status;
        Institution = institution;
        Person = person;
    }

}
