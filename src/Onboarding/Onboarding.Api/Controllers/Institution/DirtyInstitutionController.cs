 
namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("[controller]")]
[Authorize]

public class DirtyInstitutionController:ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
};


    public DirtyInstitutionController()
    {

    }



    [HttpGet("{id}", Name = "GetInstitution")]
    public IEnumerable<string> Get(int id)
    {
        return s;
    }

    [HttpPost(Name = "SaveInstitution")]
    public IEnumerable<string> save( )
    {
        return s;
    }

    [HttpPut(Name = "UpdateInstitution")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteInstitution")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
