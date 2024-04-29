using MediatR;
using Onboarding.Application.Queries.Institution.GetDirtyInstitutionById;
using Onboarding.Application.Queries.Institution.GetInstitution;
using Onboarding.Application.ViewModels.Institution;
using Shared.Domain.DTOs;

namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/[controller]")] 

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
    public async Task<ActionResult<Response<List<DirtyInstitutionViewModel>>>> Get()
    {
        return await  _sender.Send(new GetDirtyInstitutionQuery());
    }

    [HttpGet("{id}")]
    public async Task<Response<DirtyInstitutionViewModel>> GetByID(Guid id)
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
