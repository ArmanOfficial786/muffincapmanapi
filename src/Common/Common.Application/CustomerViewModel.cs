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
            CreateMap<Person, CustomerViewModel>().ForMember(m=> m.Person,opt=> opt.MapFrom(s=> s));
            CreateMap<Institution, CustomerViewModel>().ForMember(m=> m.Institution,opt=> opt.MapFrom(s=> s));
            
        }
    }



}
