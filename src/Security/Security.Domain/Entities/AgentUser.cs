namespace Security.Domain.Entities;

public class AgentUser
{
    public int Id { get; private set; }
    public User User { get; private set; }
    public Agent Agent { get; private set; }
    public DateTime FromDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ToDate { get; private set; }
    public void Terminate()
    {
        this.ToDate = DateTime.UtcNow;
    }

    public AgentUser(User user, Agent agent)
    {
        User = user;
        Agent = agent;
    }

#pragma warning disable CS8618
    private AgentUser() { }
}
