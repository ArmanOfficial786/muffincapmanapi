namespace Common.Domain.Entities;

public class Bank
{
    public int Id { get; set; }

    public string BankName { get; set; } = null!;

    public string NchlCode { get; set; } = null!;

    public string Swiftcode { get; set; } = null!;
}
