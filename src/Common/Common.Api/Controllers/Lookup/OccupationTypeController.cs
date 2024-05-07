using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Api.Controllers.Lookup;

[ApiController]
[Route("lookup/[controller]")]
public class OccupationTypeController : ControllerBase
{
    private readonly ISender _sender;


    public OccupationTypeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public async Task<ActionResult<Response<List<LookupViewModel>>>> Get()
    {
        return await _sender.Send(new GetOccupationTypeQuery());
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Response<List<LookupViewModel>>>> GetById(Guid id)
    {
        return await _sender.Send(new GetOccupationTypeByIdQuery(id));
    }

    [HttpPost]
    public async Task<Response<LookupViewModel>> save([FromBody] CreateOccupationTypeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<Response<LookupViewModel>> update([FromBody] UpdateOccupationTypeCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid id)
    {
        return await _sender.Send(new DeleteOccupationTypeCommand(id));
    }
}

