 namespace Security.Api.Controllers; 
[ApiController]
[Route("[controller]")]
[Authorize]
public class BranchController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public BranchController()
    {

    }

    [HttpGet(Name = "GetBranch")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveBranch")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateBranch")]
    public IEnumerable<string> Update()
    {
        return s;
    } 
    
    [HttpDelete(Name = "DeleteBranch")]
    public IEnumerable<string> Delete()
    {
        return s;
    } 
}
