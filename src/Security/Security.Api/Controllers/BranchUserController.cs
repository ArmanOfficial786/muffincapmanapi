 
namespace Security.Api.Controllers; 
[ApiController]
[Route("[controller]")]
[Authorize]
public class BranchUserController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public BranchUserController()
    {

    }

    [HttpGet(Name = "GetBranchUser")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveBranchUser")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateBranchUser")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateBranchUser")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}

