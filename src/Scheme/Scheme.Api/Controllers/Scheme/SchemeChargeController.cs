using Microsoft.AspNetCore.Authorization;
using MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;
using MutualFund.Application.Commands.SchemeChargeCommand.DeleteSchemeCharge;
using MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
using MutualFund.Application.Queries.SchemeChargeCommand.GetAllSchemeCharge;
using MutualFund.Application.Queries.SchemeChargeQueries.GeSchemeChargeById;
using MutualFund.Application.Queries.SchemeQueries.GetAllScheme;
using MutualFund.Application.ViewModals.Scheme;

namespace MutualFund.Api.Controllers.Scheme;

[ApiController]
[Route("MutualFund/[controller]")]
//[Authorize]
public class SchemeChargeController : ControllerBase
{
    private readonly ISender _sender;

    public SchemeChargeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<SchemeChargeViewModel>>> SaveSchemeCharge(CreateSchemeChargeCommand request)
    {
        Response<SchemeChargeViewModel> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;
    }

    [HttpGet]
    
    public async Task<ActionResult<Response<List<SchemeChargeViewModel>>>> GetSchemecharge()
    {
        return await _sender.Send(new GetAllSchemeChargeQuery());
    }
    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<SchemeChargeViewModel>>> GetSchemeCharge(Guid Id)
    {
        GetSchemeChargeByIdQuery query = new(Id);
        return await _sender.Send(query);
    }


    [HttpPut]
    public async Task<ActionResult<Response<SchemeChargeViewModel>>> Updateschemecharge(UpdateSchemeChargeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    {
        DeleteSchemeChargeCommand command = new(Id);
        return await _sender.Send(command);
    }

}
