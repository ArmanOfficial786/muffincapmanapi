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
