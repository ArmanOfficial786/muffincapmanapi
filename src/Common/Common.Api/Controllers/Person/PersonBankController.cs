 
namespace Common.Api.Controllers.Person;
[ApiController]
[Route("[controller]")]
[Authorize]
public class PersonBankController : ControllerBase
{
    private static readonly string[] s = new[]{
        "3","j","h","g",
    };

    public PersonBankController()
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
