using Common.Domain.Entities.LookupEntities;

namespace Common.Domain.Entities.PersonEntities;

public class Relative
{
    public Guid PersonId { get; set; }


    public int RelationTypeId { get; set; }

    public bool? Nominee { get; set; }

    public virtual Person Person { get; set; } = null!;
    public virtual Person RelativePerson { get; set; } = null!;

    public virtual RelationType RelationType { get; set; } = null!;
}
