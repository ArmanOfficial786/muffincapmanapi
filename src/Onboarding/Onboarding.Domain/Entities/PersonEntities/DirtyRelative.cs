using Common.Domain.Entities.LookupEntities;
using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyRelative : Relative
{
    public DirtyRelative(Guid personId, int relationTypeId, bool? nominee, Person person, Person relativePerson, RelationType relationType) : base(personId, relationTypeId, nominee, person, relativePerson, relationType)
    {
    }
}
