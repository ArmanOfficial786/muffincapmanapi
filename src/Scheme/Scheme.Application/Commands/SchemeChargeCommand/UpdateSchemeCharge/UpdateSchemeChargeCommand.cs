
using MutualFund.Domain.Enums;

namespace MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
public record UpdateSchemeChargeCommand(
    Guid Id,
     SchemeChargeType ChargeType,
    CalculationMode CalculationMode,
    decimal Rate,
    decimal RangeFrom,
    decimal RangeTo
) : IRequest<Response<SchemeChargeViewModel>>;
