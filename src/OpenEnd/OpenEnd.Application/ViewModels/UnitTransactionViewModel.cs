namespace OpenEnd.Application.ViewModels;
public class UnitTransactionViewModel
{
    public Guid Id { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Payload { get; set; }
}

public class Mapping : Profile
{
    public Mapping()
    {
        CreateMap<UnitTransaction, UnitTransactionViewModel>();
    }
}

