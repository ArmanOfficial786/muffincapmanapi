using Microsoft.AspNetCore.Authorization;
using MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;
using MutualFund.Application.Commands.SchemeChargeCommand.DeleteSchemeCharge;
using MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
using MutualFund.Application.Queries.SchemeChargeQueries.GetAllSchemeCharge;
using MutualFund.Application.Queries.SchemeChargeQueries.GeSchemeChargeById;
using MutualFund.Application.ViewModels.MutualScheme;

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
    public async Task<Response<SchemeChargeViewModel>> SaveSchemeCharge([FromBody] CreateSchemeChargeCommand request)
    {
        return await _sender.Send(request);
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
