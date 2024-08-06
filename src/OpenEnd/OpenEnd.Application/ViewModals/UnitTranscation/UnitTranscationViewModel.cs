using System.Text.Json.Serialization;
using AutoMapper;
using OpenEnd.Domain.Entities.TransactionEntities;
using OpenEnd.Domain.Enums.Transaction;

namespace OpenEnd.Application.ViewModals.UnitTranscation;
public class UnitTranscationViewModel
{
    public Guid Id { get; set; }
    public Guid SchemeCustomerId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TransactionSource TransactionSource { get; set; }
    public DateTime TransactionDate { get; set; }
    public List<UnitTransactionDetailViewModel> UnitTransactionDetails { get; set; }

    public UnitTranscationViewModel()
    {
        UnitTransactionDetails = new List<UnitTransactionDetailViewModel>();

    }
    public UnitTranscationViewModel(Guid id, Guid schemeCustomerId, TransactionSource transactionSource, DateTime transactionDate,
        List<UnitTransactionDetailViewModel> unitTransactionDetails)
    {
        Id = id;
        SchemeCustomerId = schemeCustomerId;
        TransactionSource = transactionSource;
        TransactionDate = transactionDate;
        UnitTransactionDetails = unitTransactionDetails ?? new List<UnitTransactionDetailViewModel>();
    }
}

public class UnitTransactionDetailViewModel
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TransactionType TransactionType { get; set; }
    public decimal Unit { get; set; }
    public decimal Amount { get; set; }
    public UnitTransactionDetailViewModel() { }
    public UnitTransactionDetailViewModel(TransactionType transactionType, decimal unit, decimal amount)
    {
        TransactionType = transactionType;
        Unit = unit;
        Amount = amount;
    }
}
public class Mapping : Profile
{
    public Mapping()
    {
        CreateMap<UnitTransaction, UnitTranscationViewModel>()
             .ForMember(dest => dest.UnitTransactionDetails, opt => opt.MapFrom(src => src.UnitTransactionDetails));
        CreateMap<UnitTransactionDetail, UnitTransactionDetailViewModel>();

    }
}

