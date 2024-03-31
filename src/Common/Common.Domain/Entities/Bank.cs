namespace Common.Domain.Entities;

public class Bank
{
    public int Id { get; set; }

    public string BankName { get; set; } 
    public string NchlCode { get; set; } 
    public string Swiftcode { get; set; } 
    public Bank(int id, string bankName, string nchlCode, string swiftcode)
    {
        Id = id;
        BankName = bankName;
        NchlCode = nchlCode;
        Swiftcode = swiftcode;
    }
}
