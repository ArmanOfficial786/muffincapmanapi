namespace Shared.Domain.Entities.PersonEntities;

public abstract class BaseRelative : BaseEntity
{
    public bool? Nominee { get; set; }

    public virtual RelationType RelationType { get; set; }

    public BaseRelative(bool? nominee, RelationType relationType)
    {
        Nominee = nominee;

        RelationType = relationType;
    }
#pragma warning disable CS8618
    protected BaseRelative() { }

    public void UpdateRelative(bool? nominee, RelationType relationType)
    {
        Nominee = nominee;
        RelationType = relationType;
    }
}
