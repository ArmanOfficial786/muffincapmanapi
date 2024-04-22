namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonRelative : BaseRelative
{
    public virtual DirtyPerson Relative { get; set; }
    public DirtyPersonRelative( bool? nominee, DirtyPerson relativePerson, RelationType relationType)
        : base( nominee, relationType)
    {
        Relative = relativePerson;
    }
#pragma warning disable CS8618
    private DirtyPersonRelative() { }
}
