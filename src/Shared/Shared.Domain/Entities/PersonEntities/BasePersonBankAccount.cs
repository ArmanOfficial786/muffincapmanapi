using Security.Domain.Entities.BaseEntities;

namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonBankAccount : BaseDatedEntity
{

    public Guid PersonId { get; set; }

    public Bank Bank { get; set; }
    [MaxLength(50)]
    public string AccountNumber { get; set; }

    public BasePersonBankAccount(Bank bank, string accountNumber)
    {
        Bank = bank;
        AccountNumber = accountNumber;
    }
#pragma warning disable CS8618 
    protected BasePersonBankAccount() { }
}
