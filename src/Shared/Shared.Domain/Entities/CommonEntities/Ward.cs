namespace Shared.Domain.Entities.CommonEntities;

public class Ward
{
    public int Id { get; set; }

    [MaxLength(250)]
    public int WardNo { get; set; }
    public int MunicipalityId { get; set; }

    public Ward(int id, int wardNo, int municipalityId)
    {
        Id = id;
        WardNo = wardNo;
        MunicipalityId = municipalityId;
    }
#pragma warning disable CS8618
    private Ward() { }
}
