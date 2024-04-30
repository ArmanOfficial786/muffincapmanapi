 namespace Shared.Application.ViewModel;
public class UserRegistrationViewModel
{
    public long SubmissionNo { get; set; } 
    public string Boid { get; set; } = null!;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OtpType OtpType { get; set; } 
    public string? OtpContact { get; set; }

    public int? ReferrerTypeId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }
    public virtual DirtyInstitution? Institution { get; set; }

    public virtual DirtyPerson? Person { get; set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<UserRegistration, UserRegistrationViewModel>();//.ForMember(x=>x.Institution,vm=>vm.MapFrom(prop=>prop.Institution.Name));
             
        }
    }

}
