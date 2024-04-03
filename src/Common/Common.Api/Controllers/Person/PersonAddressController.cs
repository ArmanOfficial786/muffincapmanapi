 
namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public  class PersonAddressController:ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public PersonAddressController()
    {

    }
    [HttpPost]
    public IEnumerable<string> SavePersonAddress()
    {
        return s;
    } 
    [HttpPut]
    public IEnumerable<string> UpdatePersonAddress()
    {
        return s;
    } 
    [HttpGet]
    public IEnumerable<string> GetPersonAddress()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
