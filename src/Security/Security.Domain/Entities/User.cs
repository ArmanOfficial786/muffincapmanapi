using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Security.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string? UserId { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public string? FullName => FirstName + " "
        + (!String.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "")
        + LastName;
    public string? Contact { get; set; }

    [NotMapped]
    public string? Password { get; set; }
    public string? PasswordResetToken { get; set; }
    public string? PasswordResetTokenExpiry { get; set; }
    public User EntryBy { get; set; }
    public DateTime EntryDate { get; set; }
    public Guid? CheckpointId { get; set; }
    public string? sessionId { get; set; }
    public List<UserAppModulePermission> UserModulePermissions { get; set; } = [];
    public List<Role>? Role { get; set; } = [];
    public Company Company { get; set; }

    public User(Company company, string id, string userName, string email, User entryBy)
    {
        Id = Guid.Parse(id);
        UserName = userName;
        Company = company;
        EntryBy = entryBy;
        Email = email;
        EntryDate = DateTime.UtcNow;
    }

#pragma warning disable CS8618
    private User() { }
}
