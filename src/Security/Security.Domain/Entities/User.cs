namespace Security.Domain.Entities;

public class User : IdentityUser<Guid>
{
    [MaxLength(100)]
    public string? UserId { get; private set; }

    [MaxLength(30)]
    public string? FirstName { get; private set; }

    [MaxLength(30)]
    public string? MiddleName { get; private set; }

    [MaxLength(30)]
    public string? LastName { get; private set; }
    public string? FullName =>
        FirstName + " " + (!String.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "") + LastName;

    [MaxLength(256)]
    public string? Contact { get; private set; }

    [NotMapped]
    [MaxLength(256)]
    public string? Password { get; private set; }

    [MaxLength(256)]
    public string? PasswordResetToken { get; private set; }
    public DateTime? PasswordResetTokenExpiry { get; private set; }
    public User? EntryBy { get; private set; }
    public DateTime EntryDate { get; private set; } = DateTime.UtcNow;

    [MaxLength(256)]
    public string? sessionId { get; private set; }
    private List<UserModulePermission> _userModulePermissions = [];
    public IReadOnlyCollection<UserModulePermission> UserModulePermissions =>
        _userModulePermissions.AsReadOnly();
    public Company Company { get; private set; }
    public bool IsAdmin { get; private set; }
    private List<AgentUser> _agentUsers = [];
    public IReadOnlyCollection<AgentUser> AgentUsers => _agentUsers.AsReadOnly();

    private List<UserRole> _userRoles = [];
    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

    private List<UserStatus> _userStatuses = [];
    public IReadOnlyCollection<UserStatus> UserStatuses => _userStatuses.AsReadOnly();

    public User(
        Company company,
        string userName,
        string firstName,
        string? middleName,
        string lastName,
        string email,
        string? contact,
        User? entryBy
    )
    {
        Id = Guid.NewGuid();
        UserName = userName;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Email = email;
        Contact = contact;
        Company = company;
        EntryBy = entryBy;
        EntryDate = DateTime.UtcNow;
        AddStatus(new(null));
    }

#pragma warning disable CS8618
    private User() { }

    private void AddStatus(UserStatus status)
    {
        _userStatuses.Add(status);
    }

    public void AddToAgent(Agent agent)
    {
        _agentUsers.ForEach(bu =>
        {
            bu.Terminate();
        });
        _agentUsers.Add(new AgentUser(this, agent));
    }

    public void AddRole(Role role)
    {
        _userRoles.Add(new UserRole(role));
    }

    public void RemoveRole(Guid roleId)
    {
        _userRoles.Single(x => x.Role.Id == roleId && x.ToDate == null).Terminate();
    }

    public void AddModulePermission(ModulePermission modulePermission)
    {
        _userModulePermissions.Add(new UserModulePermission(this, modulePermission));
    }

    public void RemoveModulePermission(Guid modulePermissionId)
    {
        _ = _userModulePermissions.Remove(
            _userModulePermissions.Single(x => x.ModulePermissionId == modulePermissionId)
        );
    }

    public void Terminate(string? remarks)
    {
        var currStatus = _userStatuses.SingleOrDefault(x => x.ToDate == null);
        if (currStatus != null)
        {
            currStatus.Terminate(remarks);
        }
    }

    public void Update(
        string userName,
        string firstName,
        string? middleName,
        string lastName,
        string email,
        string? contact,
        User? entryBy
    )
    {
        UserName = userName;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Email = email;
        Contact = contact;
        EntryBy = entryBy;
    }
}
