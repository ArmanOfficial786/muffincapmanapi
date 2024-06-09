using System.ComponentModel.DataAnnotations;
using Workflow.Domain.Entities.Setup;

namespace Workflow.Domain.Entities.Request;
public class RequestProcessing
{
    public Guid Id { get; set; } 
    public User ActionBy { get; set; }
    public DateTime ActionDate { get; set; }
    public WorkFlowStepAction Action { get; set; }
    public User? ForwardUser { get; set; }
    [MaxLength(1000)]
    public string? Remarks { get; set; }
   public RequestProcessing(Guid id,
       User actionBy,  
       DateTime actionDate,
       WorkFlowStepAction action,
       User? forwardUser, 
       string? remarks)
    {
        Id = id;
        ActionBy = actionBy;
        ActionDate = actionDate;
        Action = action;
        ForwardUser = forwardUser;
        Remarks = remarks;

    }
#pragma warning disable CS8618
    private RequestProcessing() { }
}
