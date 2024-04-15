namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonBankAccount
{
    public int Id { get; set; } 

    public Guid PersonId { get; set; }

    public Bank Bank { get; set; }

    public string AccountNumber { get; set; }


    public BasePersonBankAccount(Bank bank, string accountNumber)
    { 
        Bank = bank;
        AccountNumber = accountNumber;
    }
#pragma warning disable CS8618 
    public BasePersonBankAccount() { }
}
