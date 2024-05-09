using Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.CreateInstitution;
using Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;

namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]

public class DirtyInstitutionController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
};

    private readonly ISender _sender;


    public DirtyInstitutionController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> SaveInstitution([FromBody] CreateInstitutionCommand request)
    {
        return await _sender.Send(request);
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
