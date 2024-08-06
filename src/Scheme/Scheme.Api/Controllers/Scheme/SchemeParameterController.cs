using Microsoft.AspNetCore.Authorization;
using MutualFund.Application.Commands.SchemeParameterCommand.CreateSchemeParameter;
using MutualFund.Application.Commands.SchemeParameterCommand.DeleteSchemeParameter;
using MutualFund.Application.Commands.SchemeParameterCommand.UpdateSchemeParameter;
using MutualFund.Application.Queries.SchemeParameterQueries.GeSchemeParameterById;
using MutualFund.Application.Queries.SchemeParameterQueries.GetAllSchemeParameter;
using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Api.Controllers.Scheme;

[ApiController]
[Route("MutualFund/[controller]")]
[Authorize]
public class SchemeParameterController : ControllerBase
{
    private readonly ISender _sender;

    public SchemeParameterController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<SchemeParameterViewModel>>> SaveSchemeparameter(CreateSchemeParameterCommand request)
    {
        return await _sender.Send(request);

    }

    [HttpGet]
    public async Task<ActionResult<Response<List<SchemeParameterViewModel>>>> GetSchemeparameter()
    {
        return await _sender.Send(new GetAllSchemeParameterQuery());
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<SchemeParameterViewModel>>> GetSchemeparameter(Guid Id)
    {
        GetSchemeParameterByIdQuery query = new(Id);
        return await _sender.Send(query);
    }

    [HttpPut]
    public async Task<ActionResult<Response<SchemeParameterViewModel>>> Updateschemecharge(UpdateSchemeParameterCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    {
        DeleteSchemeParameterCommand command = new(Id);
        return await _sender.Send(command);
    }

}
