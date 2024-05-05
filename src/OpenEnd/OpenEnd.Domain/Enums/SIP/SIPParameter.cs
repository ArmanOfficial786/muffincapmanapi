using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenEnd.Domain.Enums.SIP;
public enum SIPParameter
{
    [Description("Monthly,Quarterly,Yearly")]
    IntervalType,
    StartDate,
    EndDate,
    Amount,

}
