namespace Common.Api.Controllers.Lookup;


[ApiController]
[Route("lookup/[controller]")]
[Authorize]
public class OccupationTypeController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public OccupationTypeController()
    {

    }

    [HttpGet(Name = "GetOccupationType")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveOccupationType")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateOccupationType")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteOccupationType")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}

