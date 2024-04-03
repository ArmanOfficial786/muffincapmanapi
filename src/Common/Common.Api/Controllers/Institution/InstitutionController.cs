 
namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("common/[controller]")]
[Authorize]

public class InstitutionController:ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
};


    public InstitutionController()
    {

    }



    [HttpGet("{id}")]
    public IEnumerable<string> Get(int id)
    {
        return s;
    }

    [HttpPost]
    public IEnumerable<string> save( )
    {
        return s;
    }

    [HttpPut]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
