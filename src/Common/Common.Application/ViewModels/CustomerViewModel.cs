namespace Common.Application.ViewModels;

public class CustomerViewModel
{
    public InstitutionQueryViewModel? Institution { get; init; }
    public PersonQueryViewModel? Person { get; init; }
    public List<SchemeViewModel>? Schemes { get; init; }

    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            _ = CreateMap<
                (
                    InstitutionQueryViewModel? institution,
                    PersonQueryViewModel? person,
                    SchemeViewModel? scheme
                ),
                CustomerViewModel
            >()
                .ForMember(dest => dest.Institution, opt => opt.MapFrom(src => src.institution))
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src.person))
                .ForMember(dest => dest.Schemes, opt => opt.MapFrom(src => src.scheme));

            _ = CreateMap<Customer, CustomerViewModel>();
        }
    }
}
