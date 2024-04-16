using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitution : BaseInstitution
{
    public DirtyInstitution(string name, string boid, string? telno, string? pan)
        : base(name, boid, telno, pan)
    {
    }

#pragma warning disable CS8618
    private DirtyInstitution() { }
}
