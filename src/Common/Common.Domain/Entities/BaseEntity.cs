namespace Common.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; }

#pragma warning disable S125 // Sections of code should not be commented out
                            //private readonly List<BaseEvent> _domainEvents = new();
}
#pragma warning restore S125 // Sections of code should not be commented out
