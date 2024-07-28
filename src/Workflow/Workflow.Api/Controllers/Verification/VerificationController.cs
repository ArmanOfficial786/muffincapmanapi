using Workflow.Application.Queries.VerificationQueries.GetVerification;
using Workflow.Application.Queries.VerificationQueries.GetVerificationList;
using Workflow.Application.Queries.VerificationQueries.GetVerificationModuleCount;

namespace Workflow.Api.Controllers.Verification;

[ApiController]
[Route("workflow/[controller]")]
[Authorize]
public class VerificationController
{

    private readonly ISender _sender;

    public VerificationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("modules")]

    public async Task<Response<List<VerificationModuleCountViewModel>>> GetModules()
    {
        return await _sender.Send(new GetVerificationModuleCountQuery());
    }

    [HttpGet("{reqId}")]
    public async Task<Response<VerificationListViewModel>> Get(Guid reqId)
    {
        return await _sender.Send(new GetVerificationRequestQuery(reqId));
    }

    [HttpGet("modules/{moduleId}")]
    public async Task<Response<List<VerificationListViewModel>>> GetByModule(Guid moduleId)
    {
        return await _sender.Send(new GetVerificationListQuery(moduleId));
    }

    [HttpPost]
    public async Task<Response<string>> Verify([FromBody] AddRequestProcessingCommand request)
    {
        return await _sender.Send(request);
    }
}
