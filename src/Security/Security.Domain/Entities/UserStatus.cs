namespace Security.Domain.Entities;

public class UserStatus(User user, string remarks)
{
    public User User { get; set; } = user;

    public DateTime FromDate { get; set; } = DateTime.UtcNow;
    public DateTime ToDate { get; set; }
    public string Remarks { get; set; } = remarks;
}
