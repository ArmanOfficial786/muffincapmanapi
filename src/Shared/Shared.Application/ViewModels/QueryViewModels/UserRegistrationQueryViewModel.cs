namespace Shared.Application.ViewModels.QueryViewModels;
public record UserRegistrationQueryViewModel
{
    public Guid Id { get; set; }
    public long SubmissionNo { get; set; }
    public string Boid { get; set; } = null!;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType OtpType { get; set; }
    public string OtpContact { get; set; }
    public int ReferrerTypeId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }
    public string SchemeSchemeNameEng { get; set; }
    public string AgentEngName { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VerificationStatus VerificationStatus { get; set; }
    public InstitutionQueryViewModel? Institution { get; set; }

    public PersonQueryViewModel? Person { get; set; }
    public string? AccessToken { get; set; }

#pragma warning disable CS8618

    public UserRegistrationQueryViewModel() { }
    public UserRegistrationQueryViewModel(Guid id,
        long submissionNo,
        string boid,
        OtpType otpType,
        string otpContact,
        int referrerTypeId,
        Status status,
        InstitutionQueryViewModel? institution,
        PersonQueryViewModel? person,
        string schemeSchemeNameEng,
        string agentEngName,
        VerificationStatus verificationStatus
        )
    {
        Id = id;
        SubmissionNo = submissionNo;
        Boid = boid;
        OtpType = otpType;
        OtpContact = otpContact;
        ReferrerTypeId = referrerTypeId;
        Status = status;
        Institution = institution;
        Person = person;
        SchemeSchemeNameEng = schemeSchemeNameEng;
        AgentEngName = agentEngName;
        VerificationStatus = verificationStatus;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<UserRegistration, UserRegistrationQueryViewModel>();
        }
    }

}
