using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workflow.Domain.Enums;
public enum ActionType
{
    ForwardToNextStep,
    ForwardToPreviousStep,
    ForwardToUser,
    ForwardToSource,
    Approve,
    Reject,
    Cancel,
    Hold
}
