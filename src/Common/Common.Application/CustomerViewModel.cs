using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.PersonEntities;
using Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
using Shared.Application.ViewModel.QueryViewModels.PersonViewModels;

namespace Common.Application;
public class CustomerViewModel
{

    public InstitutionQueryViewModel? Institution { get; init; }

    public PersonQueryViewModel? Person { get; init; }


    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<PersonQueryViewModel, CustomerViewModel>()
                 .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src))
                 .ForMember(dest => dest.Institution, opt => opt.Ignore());

            CreateMap<InstitutionQueryViewModel, CustomerViewModel>()
                .ForMember(dest => dest.Institution, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.Person, opt => opt.Ignore());

        }
    }



}
