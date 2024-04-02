
namespace Common.Api.Controllers.Institution; 

[ApiController]
[Route("[controller]")]
[Authorize]

public class DirtyInstitutionAddressController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public DirtyInstitutionAddressController()
    {

    } 

    [HttpGet(Name = "GetInstitutionAddress")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveInstitutionAddress")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateInstitutionAddress")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteInstitutionAddress")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
