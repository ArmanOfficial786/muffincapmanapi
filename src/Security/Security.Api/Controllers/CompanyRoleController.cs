using MediatR;
using Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class CompanyRoleController : ControllerBase
{
    private readonly ISender _sender;
    public CompanyRoleController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<RoleViewModel>>> SaveCompanyRole(CreateCompanyRoleCommand request)
    {
        Response<RoleViewModel> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;
    }
}
