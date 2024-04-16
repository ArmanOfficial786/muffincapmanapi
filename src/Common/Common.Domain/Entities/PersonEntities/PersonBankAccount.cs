using Shared.Domain.Entities.CommonEntities;

namespace Common.Domain.Entities.PersonEntities;

public class PersonBankAccount : BasePersonBankAccount
{  
    public PersonBankAccount( Bank bank, string accountNumber) 
        : base(bank, accountNumber)
    {

    }
#pragma warning disable CS8618
    private PersonBankAccount() { }
}
