using Common.Application.Commands.LookupCommands.CreateDocumentType;
using Common.Application.Queries.Lookup;
using Common.Application.ViewModel;
using MediatR;

namespace Common.Api.Controllers.Lookup;

[ApiController]
[Route("lookup/[controller]")]
[Authorize]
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
    public async Task<ActionResult<List<LookupViewModel>>> Get()
    {
        return await _sender.Send(new GetDocuementTypesQuery());
    }

    [HttpGet("{id}")]
    public IEnumerable<string> Get(int id)
    {
        return s;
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
