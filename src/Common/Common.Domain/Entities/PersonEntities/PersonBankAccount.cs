namespace Common.Domain.Entities.PersonEntities;

public class PersonBankAccount
{
    public int Id { get; set; }

    public Guid PersonId { get; set; }

    public int BankId { get; set; }

    public string AccountNumber { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
