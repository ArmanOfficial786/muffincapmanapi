 
namespace Common.Api.Controllers.Person;
[ApiController]
[Route("[controller]")]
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
    [HttpPost(Name ="SavePersonAddress")]
    public IEnumerable<string> SavePersonAddress()
    {
        return s;
    } 
    [HttpPut(Name ="UpdatePersonAddress")]
    public IEnumerable<string> UpdatePersonAddress()
    {
        return s;
    } 
    [HttpGet(Name ="GetPersonAddress")]
    public IEnumerable<string> GetPersonAddress()
    {
        return s;
    }
    [HttpDelete(Name = "DeletePersonAddress")]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
