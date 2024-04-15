namespace Shared.Domain.Entities.PersonEntities;

public abstract class BaseRelative
{
    public bool? Nominee { get; set; }


    public virtual RelationType RelationType { get; set; }

    public BaseRelative( bool? nominee, RelationType relationType)
    {
        Nominee = nominee;

        RelationType = relationType;
    } 
}
