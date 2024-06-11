namespace Workflow.Domain.Entities.Request;
public class RequestProcessing
{
    public Guid Id { get; set; }  = new Guid();
    public User ActionBy { get; set; }
    public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    public WorkFlowStepAction Action { get; set; }
    public User? ForwardUser { get; set; }
    [MaxLength(1000)]
    public string? Remarks { get; set; }
   public RequestProcessing(
       User actionBy,  
       WorkFlowStepAction action,
       User? forwardUser, 
       string? remarks)
    {
        ActionBy = actionBy;
        Action = action;
        ForwardUser = forwardUser;
        Remarks = remarks;

    }
#pragma warning disable CS8618
    private RequestProcessing() { }
}
