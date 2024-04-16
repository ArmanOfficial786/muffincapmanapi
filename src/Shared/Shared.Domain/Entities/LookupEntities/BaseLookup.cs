namespace Shared.Domain.Entities.LookupEntities;

public abstract class BaseLookup : BaseEntity
{
    public string? NameEng { get; set; }

    public string? NameAlt { get; set; }

    public Status Status { get; set; }

}

