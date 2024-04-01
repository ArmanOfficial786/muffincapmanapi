 
namespace Common.Api.Controllers.Lookup;


[ApiController]
[Route("lookup/[controller]")]
[Authorize]
public class RelationTypeController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public RelationTypeController()
    {

    }

    [HttpGet(Name = "GetRelationType")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveRelationType")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateRelationType")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteRelationType")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
