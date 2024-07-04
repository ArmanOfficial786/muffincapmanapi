using System.ComponentModel.DataAnnotations;

namespace OpenEnd.Domain.Entities.CustomerEntites;
public class CustomerUser : AuditableEntity
{
    [MaxLength(256)]
    public string UserName { get; private set; }
    [MaxLength(256)]
    public string? Email { get; private set; }
    public string? PasswordHash { get; private set; }
    public bool LockoutEnabled { get; private set; }
    public DateTime? LockoutEnd { get; private set; }
    public int AccessFailedCount { get; private set; }
    [MaxLength(64)]
    public string? PasswordResetToken { get; private set; }
    public DateTime? PasswordResetTokenExpiry { get; private set; }
    public Customer? Customer { get; private set; }

    public CustomerUser(
        string userName,
        string? email,
        string? passwordHash,
        bool lockoutEnabled,
        DateTime? lockoutEnd,
        int accessFailedCount,
        string? passwordResetToken,
        DateTime? passwordResetTokenExpiry,
        Customer? customer)
    {
        UserName = userName;
        Email = email;
        PasswordHash = passwordHash;
        LockoutEnabled = lockoutEnabled;
        LockoutEnd = lockoutEnd;
        AccessFailedCount = accessFailedCount;
        PasswordResetToken = passwordResetToken;
        PasswordResetTokenExpiry = passwordResetTokenExpiry;
        Customer = customer;
    }

#pragma warning disable CS8618
    public CustomerUser() { }
#pragma warning restore CS8618

    public void Update(string username, string passwordHash)
    {
        UserName = username;
        PasswordHash = passwordHash;
    }
    public void AddPasswordResetToken(string token, DateTime expiry)
    {
        PasswordResetToken = token;
        PasswordResetTokenExpiry = expiry;
    }
    public void RemovePasswordResetToken()
    {
        PasswordResetToken = null;
        PasswordResetTokenExpiry = null;
    }
}
