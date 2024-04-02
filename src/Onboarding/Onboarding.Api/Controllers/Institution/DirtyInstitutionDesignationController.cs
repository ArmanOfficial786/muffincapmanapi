 
namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyInstitutionDesignationController:ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public DirtyInstitutionDesignationController()
    {

    }

    [HttpGet(Name = "GetInstitutionDesignation")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveInstitutionDesignation")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateInstitutionDesignation")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteInstitutionDesignation")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
