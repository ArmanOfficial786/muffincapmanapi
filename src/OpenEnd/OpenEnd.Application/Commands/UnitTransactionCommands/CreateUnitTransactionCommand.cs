namespace OpenEnd.Application.Commands.UnitTransactionCommands;
public class CreateUnitTransactionCommand : IRequest<Response<UnitTransactionViewModel>>
{
    public Guid SchemeId { get; set; }
    public decimal Amount { get; set; }
    public decimal? Unit { get; set; }
    public bool IsDREP { get; set; }
    public string? ReturnURL { get; set; }
}
