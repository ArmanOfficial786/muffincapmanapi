
using Common.Application.Commands.InstitutionCommands.UpdateInstitutionAddress;

namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("common/[controller]")]
[Authorize]

public class InstitutionAddressController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public InstitutionAddressController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> Update(UpdateKYCInstitutionAddressCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
