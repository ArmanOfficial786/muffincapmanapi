namespace Shared.Domain.Entities.CommonEntities;

public class Bank:BaseDatedEntity
{ 
    public string BankName { get; set; }
    public string NchlCode { get; set; }
    public string Swiftcode { get; set; }
    public Bank( string bankName, string nchlCode, string swiftcode)
    { 
        BankName = bankName;
        NchlCode = nchlCode;
        Swiftcode = swiftcode;
    }
}
