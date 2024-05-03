using Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;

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


    [HttpGet]
    public async Task<ActionResult<Response<List<InstitutionViewModel>>>> Get()
    {
        return await  _sender.Send(new GetDirtyInstitutionQuery());
    }

    [HttpGet("{id}")]
    public async Task<Response<InstitutionViewModel>> GetByID(Guid id)
    {
        return await _sender.Send(new GetDirtyInstitutionByIdQuery(id));
    }
    [HttpPost]
    public IEnumerable<string> save()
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
