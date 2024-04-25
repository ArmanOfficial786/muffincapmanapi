using Common.Application.Queries.Common.ViewModels;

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
    public async Task<ActionResult<Response<List<CountryViewModel>>>> GetCountry()
    {
        return await _sender.Send(new GetCountriesQuery());
    } 
}
