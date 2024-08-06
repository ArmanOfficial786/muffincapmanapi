namespace OpenEnd.Api.Controllers.CustomerSIP;

[ApiController]
[Route("OpenEndSIP/[controller]")]
[Authorize]
public class CustomerSIPController : ControllerBase
{
    private readonly ISender _sender;
    public CustomerSIPController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<CustomerSIPViewModel>>> SaveCustomerSIP(CreateCustomerSIPCommand request)
    {
        return await _sender.Send(request);
    }
}
