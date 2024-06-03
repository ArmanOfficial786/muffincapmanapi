namespace MutualFund.Application.Commands.SchemeChargeCommand.DeleteSchemeCharge;
public record DeleteSchemeChargeCommand(Guid Id) : IRequest<Response<string>>;
