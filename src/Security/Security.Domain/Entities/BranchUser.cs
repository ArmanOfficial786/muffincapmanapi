namespace Security.Domain.Entities;

public class BranchUser
{
    public int Id { get; private set; }
    public User User { get; private set; }
    public Branch Branch { get; private set; }
    public DateTime FromDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; private set; }
    public void Terminate()
    {
        this.ToDate = DateTime.UtcNow;
    }

    public BranchUser(User user, Branch branch)
    {
        User = user;
        Branch = branch;
    }

#pragma warning disable CS8618
    private BranchUser() { }
}
