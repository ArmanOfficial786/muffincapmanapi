 
namespace Common.Api.Controllers.Person;
[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyPersonBankController : ControllerBase
{
    private static readonly string[] s = new[]{
        "3","j","h","g",
    };

    public DirtyPersonBankController()
    {

    }

    [HttpGet(Name = "GetPersonBankDetail")]
    public IEnumerable<string> Get()
    {
        return s;
    }


    [HttpPost(Name = "SavePersonBankDetail")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdatePersonBankDetail")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "DeletePersonBankDetail")]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
