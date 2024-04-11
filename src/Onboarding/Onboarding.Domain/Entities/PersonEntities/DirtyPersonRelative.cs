

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPersonRelative : BaseRelative
{

    public virtual Person Person { get; set; }
    public virtual Person RelativePerson { get; set; }
    public DirtyPersonRelative(Guid personId, bool? nominee, Person person, Person relativePerson, RelationType relationType) : base(personId, nominee, relationType)
    {
        Person = person;
        RelativePerson = relativePerson;
    }
}
