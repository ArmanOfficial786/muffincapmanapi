using Security.Domain.Entities.BaseEntities;

namespace Shared.Domain.Entities.CommonEntities;

public class Bank : BaseDatedEntity
{
    [MaxLength(50)]
    public string BankName { get; set; }
    [MaxLength(50)]
    public string NchlCode { get; set; }
    [MaxLength(50)]
    public string Swiftcode { get; set; }
    public Bank(string bankName, string nchlCode, string swiftcode)
    {
        BankName = bankName;
        NchlCode = nchlCode;
        Swiftcode = swiftcode;
    }
}
