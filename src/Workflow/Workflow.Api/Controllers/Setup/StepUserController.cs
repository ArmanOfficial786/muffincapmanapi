namespace Workflow.Api.Controllers.Setup;
[ApiController]
[Route("workflow/[controller]")]
[Authorize]
public class StepUserController
{
    private readonly ISender _sender;
    public StepUserController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> SaveStepUser(CreateStepUserCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<StepUserViewModel>>> UpdateStepUser(UpdateStepUserCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteStepUser(Guid id)
    {
        return await _sender.Send(new DeleteStepUserCommand(id));
    }
}
