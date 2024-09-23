using OpenEnd.Application.Commands.CreateSIPCancellation.CreateSIPCancellationCommand;

namespace OpenEnd.Api.Controllers.CustomerSIP;

[ApiController]
[Route("OpenEnd/[controller]")]

public class SIPCancellationController : ControllerBase
{
    private readonly ISender _sender;

    public SIPCancellationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<CustomerSIPViewModel>>>> GetCustomerSIPList()
    {
        var request = new GetAllCustomerSIPsQuery();
        return await _sender.Send(request);
    }
    [HttpPost]
    public async Task<ActionResult<Response<SIPCancellationViewModel>>> SaveSIPCancellation(
       CreateSIPCancellationCommand request
   )
    {
        return await _sender.Send(request);
    }
}

