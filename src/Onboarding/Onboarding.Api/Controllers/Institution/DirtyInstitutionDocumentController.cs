 

namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyInstitutionDocumentController:ControllerBase
{

    private static readonly string[] s = new[]{
  "3","j","h","g",
  };


    public DirtyInstitutionDocumentController()
    {

    }

    [HttpGet(Name = "GetInstitutionDocument")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveInstitutionDocument")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateInstitutionDocument")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteInstitutionDocument")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
