namespace Shared.Domain.Entities.CommonEntities;

public abstract class BaseDatedEntity : BaseEntity
{
    public DateOnly FromDate = DateOnly.FromDateTime(DateTime.UtcNow);

    public DateOnly? ToDate { get; private set; }

    public void Terminate()
    {
        ToDate = DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
