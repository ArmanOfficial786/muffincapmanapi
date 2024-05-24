using MutualFund.Application.Commands.SchemeCommands.DeleteScheme;
using MutualFund.Application.ViewModals.SchemeViewModels;

namespace MutualFund.Api.Controllers.Scheme;

[ApiController]
[Route("MutualFund/[controller]")]
public class SchemeController : ControllerBase
{

    private readonly ISender _sender;

  public SchemeController(ISender sender)
    {
        _sender = sender;
    }

    //[HttpGet]
    //public ActionResult<string> Test()
    //{
    //    return Ok();
    //}

    [HttpGet]
    public async Task<ActionResult<Response<List<SchemeViewModal>>>> GetScheme()
    {
        return await _sender.Send(new GetAllSchemeQuery());
    }
    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<SchemeViewModal>>> GetScheme(Guid Id)
    {
        GetSchemeByIdQuery query = new(Id);
        return await _sender.Send(query);
    }
    [HttpPost]
    public async Task<ActionResult<Response<SchemeViewModal>>> savescheme(CreateSchemeCommand request)
    
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<SchemeViewModal>>> UpdateScheme(UpdateSchemeCommand request)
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
