using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;
public record CreateSchemeChargeCommand : IRequest<Response<SchemeChargeViewModel>>
{
    public Guid SchemeId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SchemeChargeType ChargeType { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public CalculationMode CalculationMode { get; set; }
    public decimal Rate { get; set; }
    public decimal RangeFrom { get; set; }
    public decimal RangeTo { get; set; }



    public CreateSchemeChargeCommand(Guid schemeId, SchemeChargeType ChargeType, CalculationMode calculationMode, decimal rate, decimal rangeFrom, decimal rangeTo)
    {
        SchemeId = schemeId;
        this.ChargeType = ChargeType;
        this.CalculationMode = calculationMode;
        Rate = rate;
        RangeFrom = rangeFrom;
        RangeTo = rangeTo;

    }

}

