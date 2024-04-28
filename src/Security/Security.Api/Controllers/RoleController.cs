using MediatR;
using Security.Application.Commands.RoleCommands.CreateRole;
using Security.Application.Queries.RoleQueries.GetAllRoles;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
public class RoleController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public RoleController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<RoleViewModel>>>> Get()
    {
        GetAllRolesQuery query = new GetAllRolesQuery();
        return await _sender.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Response<RoleViewModel>>> save(CreateRoleCommand request)
    {
        Response<RoleViewModel> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;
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





