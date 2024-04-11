namespace Shared.Domain.Entities.LookupEntities;

public abstract class BaseLookup
{
    public int Id { get; set; }

    public string? NameEng { get; set; }

    public string? NameAlt { get; set; }

    public Status Status { get; set; }

}

