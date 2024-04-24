using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.AgentCommands.DeleteAgent;
public record DeleteAgentCommand(int Id) : IRequest<Response<string>>;
