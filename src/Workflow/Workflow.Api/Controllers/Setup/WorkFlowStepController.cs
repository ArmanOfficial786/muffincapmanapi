namespace Workflow.Api.Controllers.Setup; 
[ApiController]
[Route("workflow/[controller]")]
//[Authorize]
public class WorkFlowStepController
{
    private readonly ISender _sender;
    public WorkFlowStepController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> saveRole(CreateWorkFlowStepCommand request)
    {
        return await _sender.Send(request);
    }
}
