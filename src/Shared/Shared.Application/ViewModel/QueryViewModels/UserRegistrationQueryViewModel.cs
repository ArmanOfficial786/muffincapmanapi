namespace Shared.Application.ViewModel.QueryViewModels;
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
    public Guid SchemeId { get; set; }
    public Guid AgentId { get; set; }
    public InstitutionQueryViewModel? Institution { get; set; }

    public PersonQueryViewModel? Person { get; set; }

    public UserRegistrationQueryViewModel(Guid id,
        long submissionNo,
        string boid,
        OtpType otpType,
        string otpContact,
        int referrerTypeId,
        Status status,
        InstitutionQueryViewModel? institution,
        PersonQueryViewModel? person, 
        Guid schemeId,
        Guid agentId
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
        SchemeId = schemeId;
        AgentId = agentId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<UserRegistration, UserRegistrationQueryViewModel>();
        }
    }

}
