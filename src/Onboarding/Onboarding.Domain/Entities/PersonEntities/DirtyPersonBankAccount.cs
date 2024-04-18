using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonBankAccount : BasePersonBankAccount
{
    public DirtyPersonBankAccount( Bank bank, string accountNumber) : base(bank, accountNumber)
    {
    }
#pragma warning disable CS8618
    private DirtyPersonBankAccount() { }
}
