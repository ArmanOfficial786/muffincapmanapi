namespace Workflow.Api.Controllers.Request;
[ApiController]
[Route("workflow/[controller]")]
[Authorize]
public class RequestProcessingController
{
    private readonly ISender _sender;

    public RequestProcessingController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<Response<string>> RequestProcessing([FromBody] AddRequestProcessingCommand request)
    {
        return await _sender.Send(request);
    }
}
