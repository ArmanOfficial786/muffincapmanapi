namespace Security.Domain.Entities;
public class UserRole : IdentityUserRole<Guid>
{
    public User? EntryBy { get; private set; }
    public DateTime EntryDate { get; private set; } = DateTime.UtcNow;
    public DateTime FromDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; private set; }

    public void Terminate()
    {
        ToDate = DateTime.UtcNow;
    }

    public UserRole(Guid userid, Guid roleid)
    {
        UserId = userid;
        RoleId = roleid;
    }

    private UserRole() { }

}
