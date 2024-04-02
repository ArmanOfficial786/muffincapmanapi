namespace Common.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public  class DirtyPersonController:ControllerBase
{

    private static readonly string[] Summaries = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public DirtyPersonController()
    {

    }
    [HttpGet(Name ="GetPerson")]
    public IEnumerable<string> GetPerson()
    {
        return Summaries;
    }

    [HttpPost(Name = "SavePerson")]
    public IEnumerable<string> SavePerson()
    {
        return Summaries;
    }

    [HttpDelete(Name = "DeletePerson")]
    public IEnumerable<string> DeletePerson()
    {
        return Summaries;
    }
    [HttpPut(Name = "UpdatePerson")]
    public IEnumerable<string> UpdatePerson()
    {
        return Summaries;
    }


}
