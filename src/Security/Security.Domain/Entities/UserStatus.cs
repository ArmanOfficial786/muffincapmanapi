namespace Security.Domain.Entities;

public class UserStatus
{
    public Guid Id { get; private set; }
    public User User { get; private set; }
    public DateTime FromDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; private set; }
    [MaxLength(500)]
    public string Remarks { get; private set; }

    public UserStatus(User user, string remarks)
    {
        User = user;
        Remarks = remarks;
    }

    public void Terminate()
    {
        ToDate = DateTime.UtcNow;
        Remarks = "user deleted";
    }

#pragma warning disable CS8618
    private UserStatus() { }
}
