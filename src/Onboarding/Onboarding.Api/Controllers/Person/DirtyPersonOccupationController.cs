 

namespace Common.Api.Controllers.Person; 
 
[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyPersonOccupationController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
};


    public DirtyPersonOccupationController()
    {

    }



    [HttpGet(Name = "GetPersonOccupation")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SavePersonOccupation")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdatePersonOccupation")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeletePersonOccupation")]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
