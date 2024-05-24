using MutualFund.Domain.Entities.AgentEntities;
using MutualFund.Domain.Entities.NavEntities;
using Security.Domain.Entities.BaseEntities;

namespace MutualFund.Domain.Entities.SchemeEntities;

public class Scheme : AuditableEntity
{
    public Company Company { get; set; }

    public string SchemeNameEng { get; set; }
    public string AddressEng1 { get; set; }
    public string AddressEng2 { get; set; }
    public string PhoneNumberEng { get; set; }

    public string SchemeNameNp { get; set; }
    public string AddressNp1 { get; set; }
    public string AddressNp2 { get; set; }
    public string PhoneNumberNp { get; set; }
    public string Email { get; set; }
    public string Image { get; set; }

    private readonly List<SchemeCharge> _schemeCharges = new();

    [NotMapped]
    public IReadOnlyCollection<SchemeCharge> SchemeCharges => _schemeCharges.AsReadOnly();

    private readonly List<SchemeParameter> _schemeParameters = new();

    [NotMapped]
    public IReadOnlyCollection<SchemeParameter> SchemeParameters => _schemeParameters.AsReadOnly();
    private readonly List<Nav> _schemeNAVs = new();

    [NotMapped]
    public IReadOnlyCollection<Nav> SchemeNAVs => _schemeNAVs.AsReadOnly();

    private readonly List<SchemeAgent> _schemeAgents = new();
    [NotMapped]
    public IReadOnlyCollection<SchemeAgent> SchemeAgents => _schemeAgents.AsReadOnly();

    public Scheme(Company company,
                  string schemeNameEng,
                  string addressEng1,
                  string addressEng2,
                  string phoneNumberEng,
                  string schemeNameNp,
                  string addressNp1,
                  string addressNp2,
                  string phoneNumberNp,
                  string email,
                  string image)
    {
        Company = company;
        SchemeNameEng = schemeNameEng;
        AddressEng1 = addressEng1;
        AddressEng2 = addressEng2;
        PhoneNumberEng = phoneNumberEng;
        SchemeNameNp = schemeNameNp;
        AddressNp1 = addressNp1;
        AddressNp2 = addressNp2;
        PhoneNumberNp = phoneNumberNp;
        Email = email;
        Image = image;
    }
#pragma warning disable CS8618
    private Scheme() { }

    public void AddSchemeCharge(SchemeCharge schemeCharge)
    {
        _schemeCharges.Add(schemeCharge);
    }

    public void AddSchemParameter(SchemeParameter schemeparameter)
    {
        _schemeParameters.Add(schemeparameter);
    }

    public void AddNav(Nav nav)
    {
        _schemeNAVs.Add(nav);
    }
}


