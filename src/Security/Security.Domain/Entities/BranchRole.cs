namespace Security.Domain.Entities;
public class BranchRole
{
    public int Id { get; private set; }
    public Branch Branch { get; private set; }
    public Role Role { get; private set; }
    public DateTime FromDate { get; private set; }
    public DateTime? ToDate { get; private set; }

    public BranchRole(Role role, Branch branch)
    {
        Branch = branch;
        Role = role;
    }

#pragma warning disable CS8618
    private BranchRole() { }
}
