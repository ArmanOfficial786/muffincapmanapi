using Security.Domain.Entities.BaseEntities;

namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitution : BaseEntity
{
    [MaxLength(500)]
    public string Name { get; set; }
    [MaxLength(16)]
    public string Boid { get; set; }

    [MaxLength(25)]
    public string? TelNo { get; set; }

    [MinLength(9)]
    [MaxLength(9)]
    public string? Pan { get; set; }

    public BaseInstitution(string name, string boid, string? telNo, string? pan)
    {
        Name = name;
        Boid = boid;
        TelNo = telNo;
        Pan = pan;
    }
#pragma warning disable CS8618
    protected BaseInstitution() { }
}
