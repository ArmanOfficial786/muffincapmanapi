 
namespace Common.Api.Controllers.Person;
[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyPersonDocumentController:ControllerBase
{
    private static readonly string[] s = new[]{
        "3","j","h","g",
    };

    public DirtyPersonDocumentController()
    {

    }

    [HttpGet(Name = "GetPersonDocument")]
    public IEnumerable<string> Get()
    {
        return s;
    }


    [HttpPost(Name = "SavePersonDocument")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdatePersonDocument")]
    public IEnumerable<string> Update()
    {
        return s;
    } 
    [HttpDelete(Name = "DeletePersonDocument")]
    public IEnumerable<string> Delete()
    {
        return s;
    }

}
