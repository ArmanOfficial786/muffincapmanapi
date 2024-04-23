namespace Common.Api.Controllers.Common;
[ApiController]
[Route("common/[controller]")]
public class CountryController : ControllerBase
{
    private readonly ISender _sender;
    public CountryController(ISender sender) 
    { 
      _sender = sender;
    } 

    [HttpGet]
    public async Task<ActionResult<List<CountryViewModel>>> GetCountry()
    {
        return await _sender.Send(new GetCountriesQuery());
    }

    //[HttpGet("{id}")]
    //public async Task<ActionResult<CountryViewModel>> GetCountryById(int id)
    //{
    //    return await _sender.Send(new GetCountryByIdQuery());
    //}
}
