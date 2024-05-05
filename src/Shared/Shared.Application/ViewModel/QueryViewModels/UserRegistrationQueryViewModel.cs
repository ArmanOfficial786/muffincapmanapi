namespace Shared.Application.ViewModel.QueryViewModels;
public record UserRegistrationQueryViewModel
{
    public Guid Id { get; init; }
    public long SubmissionNo { get; init; } 
    public string Boid { get; init; } = null!;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType OtpType { get; init; } 
    public string OtpContact { get; init; }

    public int ReferrerTypeId { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; init; }
    public  InstitutionQueryViewModel? Institution { get; init; }

    public  PersonQueryViewModel? Person { get; init; }

    public UserRegistrationQueryViewModel(Guid id, long submissionNo, string boid, OtpType otpType, string otpContact, 
        int referrerTypeId, Status status, InstitutionQueryViewModel? institution, PersonQueryViewModel? person)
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
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<UserRegistration, UserRegistrationQueryViewModel>();
             
        }
    }

}
