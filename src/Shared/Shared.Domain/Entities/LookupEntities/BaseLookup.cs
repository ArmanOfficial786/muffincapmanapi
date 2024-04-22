using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public abstract class BaseLookup : BaseEntity
{
    [MaxLength(256)]
    public string? NameEng { get; set; }
    [MaxLength(256)]
    public string? NameAlt { get; set; }

    public Status Status { get; set; }

}

