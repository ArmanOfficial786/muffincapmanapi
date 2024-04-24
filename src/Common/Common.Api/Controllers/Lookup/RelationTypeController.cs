namespace Common.Api.Controllers.Lookup;


[ApiController]
[Route("lookup/[controller]")]
[Authorize]
public class RelationTypeController : ControllerBase
{
    private ISender _sender;
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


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
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
