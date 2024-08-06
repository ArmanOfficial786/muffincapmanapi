using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenEnd.Application.ViewModals.UnitTranscation;
using OpenEnd.Domain.Enums.Transaction;

namespace OpenEnd.Application.Commands.UnitTranscationCommands;
public class CreateUnitTranscationCommand : IRequest<Response<UnitTranscationViewModel>>
{
    public Guid SchemeId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalUnits { get; set; }
    public bool IsDREP { get; set; }
    public TransactionSource TransactionSource { get; set; }
    public DateTime TransactionDate { get; set; }
    public List<UnitTransactionDetailDto> UnitTransactionDetails { get; set; }
    public CreateUnitTranscationCommand()
    {
        UnitTransactionDetails = new List<UnitTransactionDetailDto>();
    }
    public CreateUnitTranscationCommand(TransactionSource transactionSource, DateTime transactionDate, List<UnitTransactionDetailDto> unitTransactionDetails)
    {
        TransactionSource = transactionSource;
        TransactionDate = transactionDate;
        UnitTransactionDetails = unitTransactionDetails ?? new List<UnitTransactionDetailDto>();
    }
}
public class UnitTransactionDetailDto
{
    public TransactionType TransactionType { get; set; }
    public decimal Unit { get; set; }
    public decimal Amount { get; set; }
    public UnitTransactionDetailDto() { }
    public UnitTransactionDetailDto(TransactionType transactionType, decimal unit, decimal amount)
    {
        TransactionType = transactionType;
        Unit = unit;
        Amount = amount;
    }
}


