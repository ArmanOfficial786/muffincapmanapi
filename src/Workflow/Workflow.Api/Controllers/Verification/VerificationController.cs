using Workflow.Application.Queries.VerificationQueries.GetVerification;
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

    [HttpGet("{moduleId}")]
    public async Task<Response<List<VerificationListViewModel>>> Get(Guid moduleId)
    {
        return await _sender.Send(new GetVerificationQuery(moduleId));
    }

    [HttpPost]
    public async Task<Response<string>> Verify([FromBody] AddRequestProcessingCommand request)
    {
        return await _sender.Send(request);
    }
}
