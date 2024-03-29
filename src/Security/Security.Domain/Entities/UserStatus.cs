namespace Security.Domain.Entities;

public class UserStatus
{
    public User User { get; set; }

    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Remarks { get; set; }

    public UserStatus(User user, string remarks)
    {
        User = user;
        FromDate = DateTime.UtcNow;
        Remarks = remarks;
    }
}
