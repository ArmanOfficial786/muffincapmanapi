namespace Security.Domain.Entities.BaseEntities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    private readonly List<BaseEvent> _domainEvents = new();
}
