namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyInstitutionContactPersonInfoController:ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public DirtyInstitutionContactPersonInfoController()
    {

    }

    [HttpGet(Name = "GetInstitutionContactPersonInfo")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveInstitutionContactPersonInfo")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateInstitutionContactPersonInfo")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteInstitutionContactPersonInfo")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
