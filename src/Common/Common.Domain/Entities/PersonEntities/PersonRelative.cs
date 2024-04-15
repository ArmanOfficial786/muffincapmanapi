
namespace Common.Domain.Entities.PersonEntities;

public class PersonRelative : BaseRelative
{
    public virtual Person Relative { get; set; }

    public PersonRelative( bool? nominee, Person relative, RelationType relationType)
        : base( nominee, relationType)
    {
        Relative = relative;
    }
#pragma warning disable CS8618
    private PersonRelative() { }
}
