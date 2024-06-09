using Microsoft.AspNetCore.Authorization;
using MutualFund.Application.Commands.NavCommand.CreateNav;
using MutualFund.Application.Commands.NavCommand.DeleteNav;
using MutualFund.Application.Commands.NavCommand.UpdateNav;
using MutualFund.Application.Queries.NavQueries.GetAllNav;
using MutualFund.Application.Queries.NavQueries.GetNavById;
using MutualFund.Application.ViewModels.MutualNav;

namespace MutualFund.Api.Controllers.Nav;

[ApiController]
[Route("MutualFund/[controller]")]
[Authorize]
public class NetAssetValueController : ControllerBase
{
    private readonly ISender _sender;

    public NetAssetValueController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<NavViewModel>>> SaveNav(CreateNavCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<NavViewModel>>> Updateschemecharge(UpdateNavCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpGet]
    public async Task<ActionResult<Response<List<NavViewModel>>>> GetSchemecharge()
    {
        return await _sender.Send(new GetAllNavQuery());
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<NavViewModel>>> GetSchemeCharge(Guid Id)
    {
        GetNavByIdQuery query = new(Id);
        return await _sender.Send(query);
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    {
        DeleteNavCommand command = new(Id);
        return await _sender.Send(command);
    }
}
