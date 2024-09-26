namespace Security.Domain.Entities;

public class Agent : AuditableEntity
{
    [MaxLength(250)]
    public string EngName { get; private set; }
    [MaxLength(250)]
    public string NepName { get; private set; }
    [MaxLength(500)]
    public string EngAddress { get; private set; }
    [MaxLength(500)]
    public string NepAddress { get; private set; }
    [MinLength(9)]
    [MaxLength(9)]
    public string Pan { get; private set; }
    [MaxLength(20)]
    public string RegNo { get; private set; }
    public bool IsParent { get; private set; }
    [MaxLength(50)]
    public string? ReferralCode { get; private set; }
    private readonly List<AgentUser> _agentUsers = [];
    public IReadOnlyCollection<AgentUser> AgentUsers => _agentUsers.AsReadOnly();
    private readonly List<AgentRole> _rolesForUser = [];
    public IReadOnlyCollection<AgentRole> RolesForUser => _rolesForUser.AsReadOnly();

    public CompanyRole? Role { get; private set; }
    public Company Company { get; private set; }

#pragma warning disable CS8618
    public Agent() { }
#pragma warning restore CS8618

    public Agent(
        string engName,
        string nepName,
        string engAddress,
        string nepAddress,
        string pan,
        string regNo,
        bool isParent,
        string referralCode,
        CompanyRole? role,
        Company company

    )
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Pan = pan;
        RegNo = regNo;
        IsParent = isParent;
        Company = company;
        ReferralCode = referralCode ?? CreateReferralCode(engName);
        Role = role;
    }

    public void AddAgentRole(AgentRole role)
    {
        _rolesForUser.Add(role);
    }

    public void Update(
        string engName,
        string nepName,
        string engAddress,
        string nepAddress,
        string pan,
        string referralCode,
        string regNo,
        CompanyRole? role
    )
    {
        EngName = engName;
        NepName = nepName;
        EngAddress = engAddress;
        NepAddress = nepAddress;
        Pan = pan;
        ReferralCode = referralCode ?? CreateReferralCode(engName);
        RegNo = regNo;
        Role = role;
    }

    public void AddUser(User user)
    {
        _agentUsers.Add(new AgentUser(user, this));
    }
    public string CreateReferralCode(string agentName)
    {
        var companyId = Company.Id.ToString();
        var regNo = RegNo.ToString().Substring(0, 4);
        var name = agentName.Replace(" ", "-").ToLower();
        var refName = name + companyId + regNo;
        return refName;
    }

}
