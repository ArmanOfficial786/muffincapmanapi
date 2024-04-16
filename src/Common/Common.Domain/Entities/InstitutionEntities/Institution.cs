using Shared.Domain.Entities.CommonEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class Institution : BaseInstitution
{

    public Institution(string name, string boid, string? telno, string? pan)
        : base(name, boid, telno, pan)
    {
    }
}
