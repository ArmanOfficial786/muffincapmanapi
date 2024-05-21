namespace Workflow.Api.Controllers.Setup;
[ApiController]
[Route("workflow/[controller]")]
//[Authorize]
public class StepRoleCommand
{
    private readonly ISender _sender;
    public StepRoleCommand(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> saveRole(CreateStepRoleCommand request)
    {
        return await _sender.Send(request);
    }
}
