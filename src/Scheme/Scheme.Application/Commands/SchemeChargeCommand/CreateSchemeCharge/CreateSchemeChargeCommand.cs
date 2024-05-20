using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MutualFund.Domain.Enums;

namespace MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;
 

public record CreateSchemeChargeCommand(
    Guid schemeId,
    SchemeChargeType ChargeType,
    CalculationMode CalculationMode,
    decimal Rate,
    decimal RangeFrom,
    decimal RangeTo

) : IRequest<Response<SchemeChargeViewModel>>;

