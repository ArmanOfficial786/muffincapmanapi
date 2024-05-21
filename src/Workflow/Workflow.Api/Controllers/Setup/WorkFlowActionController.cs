namespace Workflow.Api.Controllers.Setup; 

[ApiController]
[Route("workflow/[controller]")]
//[Authorize]
public class WorkFlowActionController
{
    private readonly ISender _sender;
    public WorkFlowActionController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> saveRole(CreateWorkFlowStepActionCommand request)
    {
        return await _sender.Send(request);
    }
}

