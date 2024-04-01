

namespace Common.Api.Controllers.Lookup;


[ApiController]
[Route("lookup/[controller]")]
[Authorize]
public class DocumentTypeController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public DocumentTypeController()
    {

    }

    [HttpGet(Name = "GetDocumentType")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpGet("{id}")]
    public IEnumerable<string> Get( int id)
    {
        return s;
    }

    [HttpPost(Name = "SaveDocumentType")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateDocumentType")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteDocumentType")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
