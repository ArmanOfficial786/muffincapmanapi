using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
public record UpdateSchemeChargeCommand : IRequest<Response<SchemeChargeViewModel>>
{
    public Guid Id { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SchemeChargeType ChargeType { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public CalculationMode CalculationMode { get; set; }
    public decimal Rate { get; set; }
    public decimal RangeFrom { get; set; }
    public decimal RangeTo { get; set; }
    public UpdateSchemeChargeCommand(
        Guid id,
        SchemeChargeType chargeType,
        CalculationMode calculationMode,
        decimal rate,
        decimal rangeFrom,
        decimal rangeTo)
    {
        Id = id;
        ChargeType = chargeType;
        CalculationMode = calculationMode;
        Rate = rate;
        RangeFrom = rangeFrom;
        RangeTo = rangeTo;
    }
}


