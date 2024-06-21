using Workflow.Application.Commands.WorkFlowStepActionCommands.UpdateWorkFlowStepAction;

namespace Workflow.Api.Controllers.Setup;

[ApiController]
[Route("workflow/[controller]")]
[Authorize]
public class WorkFlowActionController
{
    private readonly ISender _sender;
    public WorkFlowActionController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepActionViewModel>>> SaveStepAction(CreateWorkFlowStepActionCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<WorkFlowStepActionViewModel>>> UpdateStepAction(UpdateWorkFlowStepActionCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteStepAction(Guid id)
    {
        return await _sender.Send(new DeleteStepActionCommand(id));
    }
}

