using Common.Domain.Entities.LookupEntities;

namespace Common.Domain.Entities.PersonEntities;

public class Relative
{
    public Guid PersonId { get; set; }


    public int RelationTypeId { get; set; }

    public bool? Nominee { get; set; }

    public virtual Person Person { get; set; }  
    public virtual Person RelativePerson { get; set; }  

    public virtual RelationType RelationType { get; set; }  

    public Relative(Guid personId, int relationTypeId, bool? nominee, Person person, Person relativePerson, RelationType relationType)
    {
        PersonId = personId;
        RelationTypeId = relationTypeId;
        Nominee = nominee;
        Person = person;
        RelativePerson = relativePerson;
        RelationType = relationType;
    }
}
