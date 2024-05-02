using Security.Domain.Entities.BaseEntities;
using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public abstract class BaseLookup : BaseEntity
{
    [MaxLength(256)]
    public string? NameEng { get; private set; }
    [MaxLength(256)]
    public string? NameAlt { get; private set; }

    public Status Status { get; private set; }

    public BaseLookup(string nameEng, string nameAlt, Status? status = null)
    {
        NameEng = nameEng;
        NameAlt = nameAlt;
        Status = status ?? Status.Active;
    }

    protected BaseLookup() { }
    public void UpdateDetails(string nameEng, string nameAlt)
    {
        NameEng = nameEng;
        NameAlt = nameAlt;
    }
}

