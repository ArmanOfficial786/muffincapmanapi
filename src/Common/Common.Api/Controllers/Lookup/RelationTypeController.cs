using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Api.Controllers.Lookup;


[ApiController]
[Route("lookup/[controller]")]
public class RelationTypeController : ControllerBase
{
    private ISender _sender;


    public RelationTypeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<Response<List<LookupViewModel>>> Get()
    {
        return await _sender.Send(new GetRelationTypeQuery());
    }

    [HttpGet("{id}")]
    public async Task<Response<List<LookupViewModel>>> GetById(Guid id)
    {
        return await _sender.Send(new GetRelationTypeByIdQuery(id));
    }

    [HttpPost]
    public async Task<Response<LookupViewModel>> save([FromBody] CreateRelationTypeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<Response<LookupViewModel>> Update([FromBody] UpdateRelationTypeCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<String>>> Delte(Guid id)
    {
        return await _sender.Send(new DeleteRelationTypeCommand(id));
    }
}
