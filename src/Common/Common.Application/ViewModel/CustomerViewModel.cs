using MutualFund.Application.ViewModels.SchemeViewModels;

namespace Common.Application.ViewModel;
public class CustomerViewModel
{
    public InstitutionQueryViewModel? Institution { get; init; }
    public PersonQueryViewModel? Person { get; init; }
    public SchemeViewModel? Scheme { get; init; }

    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            _ = CreateMap<(InstitutionQueryViewModel? institution, PersonQueryViewModel? person, SchemeViewModel? scheme), CustomerViewModel>()
                .ForMember(dest => dest.Institution, opt => opt.MapFrom(src => src.institution))
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src.person))
                .ForMember(dest => dest.Scheme, opt => opt.MapFrom(src => src.scheme));
        }
    }



}
