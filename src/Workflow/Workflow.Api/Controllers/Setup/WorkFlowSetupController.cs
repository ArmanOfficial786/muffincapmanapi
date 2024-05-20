namespace Workflow.Api.Controllers.Setup;
[ApiController]
[Route("workflow/[controller]")]
//[Authorize]
public class WorkFlowSetupController
{
    private readonly ISender _sender;
    public WorkFlowSetupController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowSetupViewModel>>> saveSetup(CreateWorkFlowSetupCommand request)
    {
        return await _sender.Send(request);
    }
}
