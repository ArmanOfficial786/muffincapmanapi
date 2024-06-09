namespace Shared.Domain.Entities.CommonEntities;
public class DP
{
    [MaxLength(8)]
    public string Id { get; private set; }
    [MaxLength(500)]
    public string Name { get; private set; }
    public Status Status { get; private set; } = Status.Active;

    public DP(string id, string name, Status status)
    {
        Id = id;
        Name = name;
        Status = status;
    }

    public void Activate()
    {
        Status = Status.Active;
    }

    public void Deactivate()
    {
        Status = Status.Inactive;
    }

    public void Delete()
    {
        Status = Status.Deleted;
    }
}
