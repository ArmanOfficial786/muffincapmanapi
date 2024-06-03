namespace MutualFund.Application.ViewModels.SchemeViewModels;
public class SchemeViewModel
{
    public Guid Id { get; set; }
    //public Company? Company { get; private set; }

    public string? SchemeNameEng { get; private set; }
    public string? AddressEng1 { get; private set; }
    public string? AddressEng2 { get; private set; }
    public string? PhoneNumberEng { get; private set; }

    public string? SchemeNameNp { get; private set; }
    public string? AddressNp1 { get; private set; }
    public string? AddressNp2 { get; private set; }
    public string? PhoneNumberNp { get; private set; }
    public string? Email { get; private set; }
    public string? Image { get; private set; }


    public SchemeViewModel() { }

    public class Mapping : Profile
    {

        public Mapping()
        {
            CreateMap<Scheme, SchemeViewModel>();
            //.ForMember(x => x.SchemeCharge, option => option.Ignore())
            //.ForMember(x => x.SchemeParameter, option => option.Ignore());

        }

    }
}
