using OpenEnd.Domain.Entities.CustomerEntites;

namespace MutualFund.Application.ViewModels.SchemeViewModels;
public class SchemeViewModel
{
    public Guid Id { get; set; }
    public string? SchemeNameEng { get; private set; }
    public string? AddressEng1 { get; private set; }
    public string? AddressEng2 { get; private set; }
    public string? PhoneNumberEng { get; private set; }
    public string? SchemeNameNep { get; private set; }
    public string? AddressNep1 { get; private set; }
    public string? AddressNep2 { get; private set; }
    public string? PhoneNumberNep { get; private set; }
    public string? Pan { get; private set; }
    public string? Email { get; private set; }
    public string? Image { get; private set; }

    public SchemeViewModel() { }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<Scheme, SchemeViewModel>();
            _ = CreateMap<SchemeCustomer, SchemeViewModel>()
                .ForMember(target => target.Id, options => options.MapFrom(source => source.Scheme.Id))
                .ForMember(target => target.SchemeNameEng, options => options.MapFrom(source => source.Scheme.SchemeNameEng))
                .ForMember(target => target.AddressEng1, options => options.MapFrom(source => source.Scheme.AddressEng1))
                .ForMember(target => target.AddressEng2, options => options.MapFrom(source => source.Scheme.AddressEng2))
                .ForMember(target => target.PhoneNumberEng, options => options.MapFrom(source => source.Scheme.PhoneNumberEng))
                .ForMember(target => target.SchemeNameNep, options => options.MapFrom(source => source.Scheme.SchemeNameNep))
                .ForMember(target => target.AddressNep1, options => options.MapFrom(source => source.Scheme.AddressNep1))
                .ForMember(target => target.AddressNep2, options => options.MapFrom(source => source.Scheme.AddressNep2))
                .ForMember(target => target.PhoneNumberNep, options => options.MapFrom(source => source.Scheme.PhoneNumberNep))
                .ForMember(target => target.Pan, options => options.MapFrom(source => source.Scheme.Pan))
                .ForMember(target => target.Email, options => options.MapFrom(source => source.Scheme.Email))
                .ForMember(target => target.Image, options => options.MapFrom(source => source.Scheme.Image));
        }

    }
}
