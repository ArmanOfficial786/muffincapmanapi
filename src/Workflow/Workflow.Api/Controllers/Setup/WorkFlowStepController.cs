using Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;

namespace Workflow.Api.Controllers.Setup;
[ApiController]
[Route("workflow/[controller]")]
[Authorize]
public class WorkFlowStepController
{
    private readonly ISender _sender;
    public WorkFlowStepController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> SaveStep(CreateWorkFlowStepCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> updateStep(UpdateWorkFlowStepCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpGet("{stepId}")]
    public async Task<ActionResult<Response<WorkFlowStepViewModel>>> GetStepById(Guid stepId)
    {
        return await _sender.Send(new GetStepByIdQuery(stepId));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteStep(Guid id)
    {
        return await _sender.Send(new DeleteWorkflowStepCommand(id));
    }
}
