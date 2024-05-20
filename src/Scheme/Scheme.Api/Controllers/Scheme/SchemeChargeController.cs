using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MutualFund.Application.Commands.SchemeCommands.DeleteScheme;

namespace MutualFund.Api.Controllers.Scheme;
public class SchemeChargeController : ControllerBase
{
    private readonly ISender _sender;

    public SchemeChargeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]

    [HttpGet]
    public async Task<ActionResult<Response<List<SchemeViewModal>>>> GetSchemeCharge()
    {
        return await _sender.Send(new GetAllSchemeQuery());
    }
    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<SchemeViewModal>>> GetSchemeCharge(Guid Id)
    {
        GetSchemeByIdQuery query = new(Id);
        return await _sender.Send(query);
    }
    [HttpPost]
    public async Task<ActionResult<Response<SchemeViewModal>>> saveSchemeCharge(CreateSchemeCommand request)

    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<SchemeViewModal>>> UpdateSchemeCharge(UpdateSchemeCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete]
    public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    {
        DeleteSchemeCommand command = new(Id);
        return await _sender.Send(command);
    }
}
