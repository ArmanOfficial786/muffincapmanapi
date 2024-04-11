namespace Shared.Domain.Entities.PersonEntities;

public class BasePersonBankAccount
{
    public int Id { get; set; }

    public Guid PersonId { get; set; }

    public int BankId { get; set; }

    public string AccountNumber { get; set; }


    public BasePersonBankAccount(int id, Guid personId, int bankId, string accountNumber)
    {
        Id = id;
        PersonId = personId;
        BankId = bankId;
        AccountNumber = accountNumber;
    }
}
