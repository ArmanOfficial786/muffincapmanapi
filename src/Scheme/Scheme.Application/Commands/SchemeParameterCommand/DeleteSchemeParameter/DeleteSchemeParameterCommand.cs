using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MutualFund.Application.Commands.SchemeParameterCommand.DeleteSchemeParameter;
public record DeleteSchemeParameterCommand(Guid Id) : IRequest<Response<string>>;
