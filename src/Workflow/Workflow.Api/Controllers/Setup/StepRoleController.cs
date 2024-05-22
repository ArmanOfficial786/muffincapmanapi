namespace Workflow.Api.Controllers.Setup;
[ApiController]
[Route("workflow/[controller]")]
[Authorize]
public class StepRoleController
{
    private readonly ISender _sender;
    public StepRoleController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> SaveStepRole(CreateStepRoleCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> UpdateStepRole(UpdateStepRoleCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteStepRole(Guid id)
    {
        return await _sender.Send(new DeleteStepRoleCommand(id));
    }
}
