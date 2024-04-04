namespace Common.Domain.Entities.AddressEntities;

public class Municipality:AuditableEntity
{
    public int MunicipalityId { get; set; }

    public string Name { get; set; } 

    public int ProvinceId { get; set; }

    public virtual Province Province { get; set; } 

    public Municipality(int id, string name, int provinceId, Province province)
    {
        MunicipalityId = id;
        Name = name;
        ProvinceId = provinceId;
        Province = province;
    }
}
