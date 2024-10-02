using OpenEnd.Application.Commands.CreateSIPCancellation.CreateSIPCancellationCommand;
using OpenEnd.Application.Commands.SIPInstallmentCommands.CreateSIPInstallment;

namespace OpenEnd.Api.Controllers.CustomerSIP;

[ApiController]
[Route("OpenEnd/[controller]")]
[Authorize]
public class CustomerSIPController : ControllerBase
{
    private readonly ISender _sender;

    public CustomerSIPController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<CustomerSIPViewModel>>>> GetCustomerSIPList()
    {
        var request = new GetAllCustomerSIPsQuery();
        return await _sender.Send(request);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<CustomerSIPViewModel>>> GetCustomerSIPList(Guid id)
    {
        var request = new GetCustomerSIPByIdQuery(id);
        return await _sender.Send(request);
    }

    [HttpGet("{id}/installments")]
    public async Task<ActionResult<Response<List<SIPInstallmentViewModel>>>> GetInstallments(
        Guid id
    )
    {
        var request = new GetSIPInstallmentsQuery(id);
        return await _sender.Send(request);
    }

    [HttpPost]
    public async Task<ActionResult<Response<CustomerSIPViewModel>>> SaveCustomerSIP(
        CreateCustomerSIPCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<Response<SIPCancellationViewModel>>> CancelCustomerSIP(
        CreateSIPCancellationCommand request
    )
    {
        return await _sender.Send(request);
    }
    
    [HttpGet("{id}/amendments")]
    public async Task<ActionResult<Response<List<SIPAmendmentListViewModel>>>> GetAmendments(
        Guid id
    )
    {
        var request = new GetSIPAmendmentsQuery(id);
        return await _sender.Send(request);
    }

    [HttpPost("installment")]
    public async Task<ActionResult<Response<List<SIPInstallmentViewModel>>>> SaveSIPInstallment(CreateSIPInstallmentCommand request)
    {
        var response= await _sender.Send(request);
        return Ok(response);
    }

}
