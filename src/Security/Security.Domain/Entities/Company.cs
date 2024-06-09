namespace Security.Domain.Entities;
public class Company
{
    public int Id { get; private set; }
    [MaxLength(256)]
    public string EngName { get; private set; }
    [MaxLength(256)]
    public string NepName { get; private set; }
    [MaxLength(500)]
    public string EngAddress { get; private set; }
    [MaxLength(500)]
    public string NepAddress { get; private set; }
    [MaxLength(20)]
    public string Phone1 { get; private set; }
    [MaxLength(20)]
    public string Phone2 { get; private set; }
    [DataType(DataType.EmailAddress)]
    [MaxLength(256)]
    public string Email { get; private set; }
    [MinLength(9)]
    [MaxLength(9)]
    public string Pan { get; private set; }
    [MaxLength(20)]
    public string RegNo { get; private set; }
    [DataType(DataType.Url)]
    [MaxLength(256)]
    public string Url { get; private set; }

    private readonly List<CompanyRole> _rolesForAgent = new();
    public IReadOnlyCollection<CompanyRole> RolesForAgent => _rolesForAgent.AsReadOnly();

    private readonly List<Agent> _agents = new();
    public IReadOnlyCollection<Agent> Agents => _agents.AsReadOnly();

    public Company(string engName,
                   string nepName,
                   string engAddress,
                   string nepAddress,
                   string phone1,
                   string phone2,
                   string email,
                   string url,
                   string pan,
                   string regNo)
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Phone1 = phone1;
        Phone2 = phone2;
        Email = email;
        Pan = pan;
        RegNo = regNo;
        Url = url;
    }

    public void AddCompanyRole(CompanyRole role)
    {
        _rolesForAgent.Add(role);
    }

    public void AddAgent(Agent agent)
    {
        _agents.Add(agent);
    }
}
