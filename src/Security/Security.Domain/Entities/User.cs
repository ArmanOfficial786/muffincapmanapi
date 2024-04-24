namespace Security.Domain.Entities;

public class User : IdentityUser<Guid>
{
    [MaxLength(100)]
    public string? UserId { get; set; }
    [MaxLength(30)]
    public string? FirstName { get; set; }
    [MaxLength(30)]
    public string? MiddleName { get; set; }
    [MaxLength(30)]
    public string? LastName { get; set; }
    public string? FullName => FirstName + " "
        + (!String.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "")
        + LastName;
    [MaxLength(256)]
    public string? Contact { get; set; }

    [NotMapped]
    [MaxLength(256)]
    public string? Password { get; set; }
    [MaxLength(256)]
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }
    public User? EntryBy { get; set; }
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    [MaxLength(256)]
    public string? sessionId { get; set; }
    public List<UserModulePermission> UserModulePermissions { get; set; } = [];
    public Company Company { get; set; }

    public User(
        Company company,
        string userName,
        string firstName,
        string? middleName,
        string lastName,
        string email,
        User? entryBy
    )
    {
        Id = Guid.NewGuid();
        UserName = userName;
        Company = company;
        EntryBy = entryBy;
        Email = email;
        EntryDate = DateTime.UtcNow;
    }

#pragma warning disable CS8618
    private User() { }
}
