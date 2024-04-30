using MediatR;
using Onboarding.Application.Commands.Institution.DirtyInstitutionAddressCommands.CreateDirtyInstitution;
using Shared.Application.ViewModel.InstitutionViewModels;
using Shared.Domain.DTOs;

namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/[controller]")] 

public class DirtyInstitutionAddressController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };
    private ISender _sender;


    public DirtyInstitutionAddressController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public async  Task<ActionResult<Response<InstitutionAddressViewModel>>> save([FromBody] CreateDirtyInstitutionAddressCommand request)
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
