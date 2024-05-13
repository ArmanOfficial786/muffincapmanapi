namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonRelative : BaseRelative
{
    public virtual DirtyPerson Relative { get; set; }
    public DirtyPersonRelative(DirtyPerson relativePerson, RelationType relationType, bool? nominee)
        : base(nominee, relationType)
    {
        Relative = relativePerson;
    }
#pragma warning disable CS8618
    private DirtyPersonRelative() { }

    public void UpdatePersonRelative(DirtyPerson relativePerson, RelationType relationType, bool? nominee)
    {
        Relative = relativePerson;
        RelationType = relationType;
        Nominee = nominee;
    }
}
