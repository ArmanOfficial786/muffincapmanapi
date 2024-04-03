using Common.Domain.Entities.LookupEntities;
using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyRelative : Relative
{
    public DirtyRelative(Guid personId, bool? nominee, Person person, Person relativePerson, RelationType relationType) : base(personId, nominee, person, relativePerson, relationType)
    {
    }
}
