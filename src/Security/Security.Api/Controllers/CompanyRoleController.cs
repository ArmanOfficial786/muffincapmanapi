using MediatR;
using Security.Application.Commands.CompanyRoleCommands.DeleteCompanyRole;
using Security.Application.Commands.CompanyRoleCommands.UpdateCompanyRole;
using Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
using Security.Application.Queries.CompanyRoleQueries.GetCompanyRoleById;
using Security.Application.Queries.CompanyRoleQueries.GetAllCompanyRoles;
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

    [HttpPut]
    public async Task<ActionResult<Response<RoleViewModel>>> UpdateCompanyRole(UpdateCompanyRoleCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<RoleListViewModel>>>> GetCompanyRole()
    {
        GetAllCompanyRolesQuery query = new();
        return await _sender.Send(query);
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<RoleViewModel>>> GetCompanyRole(Guid Id)
    {
        GetCompanyRoleByIdQuery query = new(Id);
        return await _sender.Send(query);
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> DeleteCompanyRole(Guid Id)
    {
        DeleteCompanyRoleCommand query = new(Id);
        return await _sender.Send(query);
    }
}
