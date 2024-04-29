using MediatR;
using Onboarding.Application.Commands.Institution.DirtyInstitutionContactCommands.CreateDirtyInstitutionContact;
using Onboarding.Application.ViewModels.Institution;
using Shared.Domain.DTOs;

namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/[controller]")] 
public class DirtyInstitutionContactController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };
    private readonly ISender _sender;


    public DirtyInstitutionContactController(ISender sender)
    {
        _sender = sender;
    }      
      
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public async Task<ActionResult<Response<DirtyInstitutionContactViewModel>>> save([FromBody] CreateDirtyInstitutionContactCommand request)
    {
        return await _sender.Send(request); //CreateDirtyInstitutionContactCommand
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
