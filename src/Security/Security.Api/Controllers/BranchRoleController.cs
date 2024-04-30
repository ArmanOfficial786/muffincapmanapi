using MediatR;
using Security.Application.Commands.BranchRoleCommands.CreateBranchRole;
using Security.Application.Commands.BranchRoleCommands.DeleteBranchRole;
using Security.Application.Commands.BranchRoleCommands.UpdateBranchRole;
using Security.Application.Queries.BranchRoleQueries.GetAllBranchRoles;
using Security.Application.Queries.BranchRoleQueries.GetBranchRoleById;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class BranchRoleController : ControllerBase
{
    private readonly ISender _sender;

    public BranchRoleController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<RoleViewModel>>> CreateBranchRole([FromBody] CreateBranchRoleCommand command)
    {
        Response<RoleViewModel> response = await _sender.Send(command);
        return response.Success ? Created("", response) : response;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<RoleShortViewModel>>>> GetBranchRole()
    {
        GetAllBranchRolesQuery query = new();
        return await _sender.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<RoleViewModel>>> GetBranchRole([FromRoute] Guid id)
    {
        GetBranchRoleByIdQuery query = new(id);
        return await _sender.Send(query);
    }

    [HttpPut]
    public async Task<ActionResult<Response<RoleViewModel>>> UpdateBranchRole([FromBody] UpdateBranchRoleCommand command)
    {
        return await _sender.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteBranchRole([FromRoute] Guid id)
    {
        DeleteBranchRoleCommand query = new(id);
        return await _sender.Send(query);
    }
}
