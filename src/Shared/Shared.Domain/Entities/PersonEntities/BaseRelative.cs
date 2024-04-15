namespace Shared.Domain.Entities.PersonEntities;

public abstract class BaseRelative
{
    public Guid PersonId { get; set; }

    public bool? Nominee { get; set; }


    public virtual RelationType RelationType { get; set; }

    public BaseRelative(Guid personId, bool? nominee, RelationType relationType)
    {
        PersonId = personId;
        Nominee = nominee;

        RelationType = relationType;
    }
}
