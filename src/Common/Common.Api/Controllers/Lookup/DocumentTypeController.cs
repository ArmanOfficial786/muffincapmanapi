using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Api.Controllers.Lookup;

[ApiController]
[Route("lookup/[controller]")]
//[Authorize]
public class DocumentTypeController : ControllerBase
{
    private readonly ISender _sender;

    public DocumentTypeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<DocumentTypeViewModel>>>> Get()
    {
        return await _sender.Send(new GetDocumentTypesQuery());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<List<DocumentTypeViewModel>>>> GetByid(Guid id)
    {
        return await _sender.Send(new GetDocumentTypesByIdQuery(id));
    }

    [HttpPost]
    public async Task<ActionResult<Response<DocumentTypeViewModel>>> save([FromBody] CreateDocumentTypeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<DocumentTypeViewModel>>> Update([FromBody] UpdateDocumentTypeCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteDocumentType(Guid id)
    {
        return await _sender.Send(new DeleteDocumntTypeCommand(id));
    }
}
