using System.ComponentModel;

namespace Workflow.Domain.Enums;
public enum ActionType
{
    [Description("Forwarded To Next Step")]
    ForwardToNextStep,
    [Description("Forwarded To Previous Step")]
    ForwardToPreviousStep,
    [Description("Forwarded To User")]
    ForwardToUser,
    [Description("Forwarded To Source")]
    ForwardToSource,
    [Description("Approved")]
    Approve,
    [Description("Rejected")]
    Reject,
    [Description("Cancelled")]
    Cancel,
    [Description("On Hold")]
    Hold
}
