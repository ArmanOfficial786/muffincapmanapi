using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scheme.Domain.Agent;
public class SchemeAgent :BaseDatedEntity
{
    public int CompanyId { get; set; }
    public Guid AgentId { get; set; }
    public Guid SchemeId { get; set; }
}
