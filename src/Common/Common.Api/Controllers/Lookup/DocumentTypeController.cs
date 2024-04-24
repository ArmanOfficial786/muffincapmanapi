using Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentTypesById;

namespace Common.Api.Controllers.Lookup;

[ApiController]
[Route("lookup/[controller]")]
public class DocumentTypeController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };

    private readonly ISender _sender;

    public DocumentTypeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<LookupViewModel>>>> Get()
    {
        return await _sender.Send(new GetDocumentTypesQuery());
    }

    [HttpGet("{id}")] 
    public async Task<ActionResult<Response<List<LookupViewModel>>>> GetByid(Guid id)
    {
        return await _sender.Send(new GetDocumentTypesByIdQuery(id));
    }

    [HttpPost]
    public async Task<ActionResult<LookupViewModel>> save([FromBody] CreateDocumentTypeCommand request)
    {
        return await _sender.Send(request);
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
