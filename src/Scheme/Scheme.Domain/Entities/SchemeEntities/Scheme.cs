using MutualFund.Domain.Entities.AgentEntities;
using MutualFund.Domain.Entities.NavEntities;
using Security.Domain.Entities.BaseEntities;
using System;
using System.ComponentModel.DataAnnotations;

namespace MutualFund.Domain.Entities.SchemeEntities;

public class Scheme : AuditableEntity
{
    public Company Company { get; private set; }
    [MaxLength(256)]
    public string SchemeNameEng { get; private set; }
    [MaxLength(500)]
    public string AddressEng1 { get; private set; }
    [MaxLength(500)]
    public string AddressEng2 { get; private set; }
    [MaxLength(20)]
    public string PhoneNumberEng { get; private set; }
    [MaxLength(500)]
    public string SchemeNameNp { get; private set; }
    [MaxLength(500)]
    public string AddressNp1 { get; private set; }
    [MaxLength(500)]
    public string AddressNp2 { get; private set; }
    [MaxLength(20)]
    public string PhoneNumberNp { get; private set; }
    [MaxLength(9)]
    [MinLength(9)]
    public string Pan { get; private set; } 
    [MaxLength(20)]  
    public string Email { get; private set; }
    [MaxLength(500)]
    public string Image { get; private set; }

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

    public Scheme(
                  Company company,
                  string schemeNameEng,
                  string addressEng1,
                  string addressEng2,
                  string phoneNumberEng,
                  string schemeNameNp,
                  string addressNp1,
                  string addressNp2,
                  string phoneNumberNp,
                  string pan,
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
        Pan = pan;
        Email = email;
        Image = image;
    }

#pragma warning disable CS8618
    public Scheme() { }
    public void Update(
                  string schemeNameEng,
                  string addressEng1,
                  string addressEng2,
                  string phoneNumberEng,
                  string schemeNameNp,
                  string addressNp1,
                  string addressNp2,
                  string phoneNumberNp,
                  string pan,
                  string email,
                  string image)
    {
        SchemeNameEng = schemeNameEng;
        AddressEng1 = addressEng1;
        AddressEng2 = addressEng2;
        PhoneNumberEng = phoneNumberEng;
        SchemeNameNp = schemeNameNp;
        AddressNp1 = addressNp1;
        AddressNp2 = addressNp2;
        PhoneNumberNp = phoneNumberNp;
        Pan = pan;
        Email = email;
        Image = image;
    }
    public void Update(Scheme other)
    {
        SchemeNameEng = other.SchemeNameEng;
        AddressEng1 = other.AddressEng1;
        AddressEng2 = other.AddressEng2;
        PhoneNumberEng = other.PhoneNumberEng;
        SchemeNameNp = other.SchemeNameNp;
        AddressNp1 = other.AddressNp1;
        AddressNp2 = other.AddressNp2;
        PhoneNumberNp = other.PhoneNumberNp;
        Pan = other.Pan;
        Email = other.Email;
        Image = other.Image;

    }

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
