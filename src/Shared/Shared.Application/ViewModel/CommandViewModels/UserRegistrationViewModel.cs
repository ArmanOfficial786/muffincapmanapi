namespace Shared.Application.ViewModel.CommandViewModels;
public record UserRegistrationViewModel
{
    public long SubmissionNo { get; set; }
    public string Boid { get; set; } = null!;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType OtpType { get; set; }
    public string OtpContact { get; set; }

    public int ReferrerTypeId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }
    public InstitutionViewModels.InstitutionViewModel? Institution { get; set; }

    public PersonViewModels.PersonViewModel? Person { get; set; }
    public UserRegistrationViewModel(long submissionNo, string boid, OtpType otpType, string otpContact,
       int referrerTypeId, Status status, InstitutionViewModels.InstitutionViewModel? institution, PersonViewModels.PersonViewModel? person)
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

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<UserRegistration, UserRegistrationViewModel>();

        }
    }

}
