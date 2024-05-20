using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MutualFund.Domain.Enums;
using Security.Domain.Entities;

namespace MutualFund.Application.ViewModals.Scheme;
public class SchemeChargeViewModel
{
    public SchemeChargeType ChargeType { get; private set; }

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
