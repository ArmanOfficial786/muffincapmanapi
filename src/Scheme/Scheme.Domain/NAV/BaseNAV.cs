using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scheme.Domain.NAV;
public class BaseNAV:BaseDatedEntity
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public Guid SchemeId { get; set; }
    public decimal NavValue { get; set; }
    public DateOnly NavDate { get; set; }
}
