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
    public string? FullName => FirstName + " "
        + (!String.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "")
        + LastName;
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
    public List<UserModulePermission> UserModulePermissions { get; private set; } = [];
    public Company Company { get; private set; }
    public bool IsAdmin { get; private set; }

    private List<UserRole> _userRoles = [];
    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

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
    }

#pragma warning disable CS8618
    private User() { }

    public void AddRole(Role role)
    {
        _userRoles.Add(new UserRole(this.Id, role.Id));
    }
}
