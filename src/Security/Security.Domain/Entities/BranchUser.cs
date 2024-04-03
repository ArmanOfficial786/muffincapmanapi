namespace Security.Domain.Entities;

public class BranchUser(User user, Branch branch)
{
    public int Id { get; set; }
    public User User { get; set; } = user;
    public Branch Branch { get; set; } = branch;
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
