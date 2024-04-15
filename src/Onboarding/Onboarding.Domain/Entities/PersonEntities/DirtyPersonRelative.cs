namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonRelative : BaseRelative
{

    public virtual DirtyPerson Person { get; set; }
    public virtual DirtyPerson RelativePerson { get; set; }


    public DirtyPersonRelative( bool? nominee, DirtyPerson person, DirtyPerson relativePerson, RelationType relationType)
        : base( nominee, relationType)
    {
        Person = person;
        RelativePerson = relativePerson;
    }
#pragma warning disable CS8618
    private DirtyPersonRelative() { }
}
