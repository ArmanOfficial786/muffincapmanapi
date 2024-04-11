
namespace Common.Domain.Entities.PersonEntities;

public class Relative: BaseRelative
{

    public virtual Person Person { get; set; }
    public virtual Person RelativePerson { get; set; }


    public Relative(Guid personId, bool? nominee, Person person, Person relativePerson, RelationType relationType)
        :base(personId, nominee, relationType)
    {
        Person = person;
        RelativePerson = relativePerson;
    }
}
