namespace MutualFund.Application.ViewModels.MutualScheme;
public class SchemeChargeViewModel
{
    public Guid Id { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SchemeChargeType ChargeType { get; private set; }
    //public string ChargeTypeName => ChargeType.ToString();

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public CalculationMode CalculationMode { get; private set; }
    public decimal Rate { get; private set; }
    public decimal RangeFrom { get; private set; }
    public decimal RangeTo { get; private set; }
    public SchemeChargeViewModel() { }
#pragma warning disable CS8618
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<SchemeCharge, SchemeChargeViewModel>();
        }
    }

}
