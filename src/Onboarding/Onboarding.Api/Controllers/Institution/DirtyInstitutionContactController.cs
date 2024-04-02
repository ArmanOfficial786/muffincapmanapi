namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyInstitutionContactController:ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public DirtyInstitutionContactController()
    {

    } 

    [HttpGet(Name = "GetInstitutionContact")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveInstitutionContact")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateInstitutionContact")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteInstitutionContact")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
