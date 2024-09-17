namespace Security.Domain.Entities;

public class UserStatus
{
    public Guid Id { get; private set; }
    public DateTime FromDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; private set; }
    public bool IsActive => !ToDate.HasValue || ToDate.Value > DateTime.UtcNow;

    [MaxLength(500)]
    public string? Remarks { get; private set; }

    public UserStatus(string? remarks = null)
    {
        Remarks = remarks ?? "User created";
    }

    public void Terminate(string? remarks = null)
    {
        ToDate = DateTime.UtcNow;
        Remarks = Remarks + "\n" + remarks ?? "User deleted";
    }

#pragma warning disable CS8618
    private UserStatus() { }
}
