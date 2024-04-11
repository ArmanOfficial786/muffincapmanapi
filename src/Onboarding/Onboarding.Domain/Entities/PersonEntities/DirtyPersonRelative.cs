namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonRelative : BaseRelative
{

    public virtual DirtyPerson Person { get; set; }
    public virtual DirtyPerson RelativePerson { get; set; }


    public DirtyPersonRelative(Guid personId, bool? nominee, DirtyPerson person, DirtyPerson relativePerson, RelationType relationType)
        : base(personId, nominee, relationType)
    {
        Person = person;
        RelativePerson = relativePerson;
    }
}
