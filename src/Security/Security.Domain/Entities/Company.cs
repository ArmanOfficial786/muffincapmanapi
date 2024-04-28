namespace Security.Domain.Entities;
public class Company
{
    public int Id { get; private set; }
    public string EngName { get; private set; }
    public string NepName { get; private set; }
    public string EngAddress { get; private set; }
    public string NepAddress { get; private set; }
    public string Phone1 { get; private set; }
    public string Phone2 { get; private set; }
    public string Email { get; private set; }
    public string Pan { get; private set; }
    public string RegNo { get; private set; }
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
}
