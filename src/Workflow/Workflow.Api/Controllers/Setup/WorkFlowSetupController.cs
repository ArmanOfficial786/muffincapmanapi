using Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetAllSetup;
using Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpByModuleId;
using Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpBySetupId;

namespace Workflow.Api.Controllers.Setup;
[ApiController]
[Route("workflow/[controller]")]
[Authorize]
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
    [HttpGet]
    public async Task<ActionResult<Response<List<WorkFlowSetupViewModel>>>> GetallSetUp()
    {
        return await _sender.Send(new GetAllWorkflowSetupQuery());
    }
    [HttpGet("module/{moduleId}")]
    public async Task<ActionResult<Response<WorkFlowSetupViewModel>>> GetSetUpByModuleId(Guid moduleId)
    {
        return await _sender.Send(new GetSetupByModuleIdQuery(moduleId));
    }
    [HttpGet("setup/{setUpId}")]
    public async Task<ActionResult<Response<List<WorkFlowSetupViewModel>>>> GetSetUpById(Guid setUpId)
    {
        return await _sender.Send(new GetAllWorkflowSetupQuery());
    }

}
