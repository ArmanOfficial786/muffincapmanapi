using OpenEnd.Application.Commands.SIPAmendment.CreateCustomerSIPAmendment;

namespace OpenEnd.Api.Controllers.CustomerSIPAmendment;

[ApiController]
[Route("OpenEnd/[controller]")]
[Authorize]
public class CustomerSIPAmendmentController : ControllerBase
{
    private readonly ISender _sender;

    public CustomerSIPAmendmentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<
        ActionResult<Response<CustomerSIPAmendmentViewModel>>
    > SaveCustomerSIPAmendment(CreateCustomerSIPAmendmentCommand request)
    {
        return await _sender.Send(request);
    }
}
