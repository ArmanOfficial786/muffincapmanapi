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
    [MaxLength(256)]
    public string SchemeNameNep { get; private set; }
    [MaxLength(500)]
    public string AddressNep1 { get; private set; }
    [MaxLength(500)]
    public string AddressNep2 { get; private set; }
    [MaxLength(20)]
    public string PhoneNumberNep{ get; private set; }
    [MaxLength(9)]
    [MinLength(9)]
    public string Pan { get; private set; }
    [MaxLength(256)]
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
                  string schemeNameNep,
                  string addressNep1,
                  string addressNep2,
                  string phoneNumberNep,
                  string pan,
                  string email,
                  string image)
    {
        Company = company;
        SchemeNameEng = schemeNameEng;
        AddressEng1 = addressEng1;
        AddressEng2 = addressEng2;
        PhoneNumberEng = phoneNumberEng;
        SchemeNameNep = schemeNameNep;
        AddressNep1 = addressNep1;
        AddressNep2 = addressNep2;
        PhoneNumberNep = phoneNumberNep;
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
                  string schemeNameNep,
                  string addressNep1,
                  string addressNep2,
                  string phoneNumberNep,
                  string pan,
                  string email,
                  string image)
    {
        SchemeNameEng = schemeNameEng;
        AddressEng1 = addressEng1;
        AddressEng2 = addressEng2;
        PhoneNumberEng = phoneNumberEng;
        SchemeNameNep = schemeNameNep;
        AddressNep1 = addressNep1;
        AddressNep2 = addressNep2;
        PhoneNumberNep = phoneNumberNep;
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
        SchemeNameNep = other.SchemeNameNep;
        AddressNep1 = other.AddressNep1;
        AddressNep2 = other.AddressNep2;
        PhoneNumberNep = other.PhoneNumberNep;
        Pan = other.Pan;
        Email = other.Email;
        Image = other.Image;

    }

    public void AddSchemeCharge(SchemeCharge schemeCharge)
    {
        _schemeCharges.Add(schemeCharge);
    }

    public void AddSchemParameter(SchemeParameter schemeParameter)
    {
        _schemeParameters.Add(schemeParameter);
    }

    public void AddNav(Nav nav)
    {
        _schemeNAVs.Add(nav);
    }
}
