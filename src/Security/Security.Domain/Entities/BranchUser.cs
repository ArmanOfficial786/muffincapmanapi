namespace Security.Domain.Entities;

public class BranchUser
{
    public int Id { get; set; }
    public User User { get; set; }
    public Branch Branch { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public BranchUser(User user, Branch branch)
    {
        User = user;
        Branch = branch;
    }
}
