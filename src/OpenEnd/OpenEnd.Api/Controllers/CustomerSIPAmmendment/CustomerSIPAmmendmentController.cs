using OpenEnd.Application.Commands.SIPAmmendment.CreateCustomerSIPAmmendment;

namespace OpenEnd.Api.Controllers.CustomerSIPAmmendment;

[ApiController]
[Route("OpenEnd/[controller]")]
[Authorize]
public class CustomerSIPAmmendmentController : ControllerBase
{
    private readonly ISender _sender;
    public CustomerSIPAmmendmentController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<CustomerSIPAmmendmentViewModel>>> SaveCustomerSIPAmmendment(CreateCustomerSIPAmmendmentCommand request)
    {
        return await _sender.Send(request);
    }
}
