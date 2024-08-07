namespace Shared.Application.ViewModels.CommandViewModels;
public record UserRegistrationViewModel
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
    public InstitutionViewModels.InstitutionViewModel? Institution { get; init; }

    public PersonViewModels.PersonViewModel? Person { get; init; }
    public string? AccessToken { get; set; }
    public UserRegistrationViewModel(Guid id, long submissionNo, string boid, OtpType otpType, string otpContact,
       int referrerTypeId, Status status, InstitutionViewModels.InstitutionViewModel? institution, PersonViewModels.PersonViewModel? person)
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
            _ = CreateMap<UserRegistration, UserRegistrationViewModel>();

        }
    }

}
