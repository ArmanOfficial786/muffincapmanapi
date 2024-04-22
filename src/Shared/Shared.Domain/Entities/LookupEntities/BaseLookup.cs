using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public abstract class BaseLookup(string nameEng, string nameAlt, Status? status = null) : BaseEntity
{
    [MaxLength(256)]
    public string? NameEng { get; private set; } = nameEng;
    [MaxLength(256)]
    public string? NameAlt { get; private set; } = nameAlt;

    public Status Status { get; private set; } = status ?? Status.Active;

}

