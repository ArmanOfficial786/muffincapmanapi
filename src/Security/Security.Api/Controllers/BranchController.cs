using MediatR;
using Security.Application.Commands.BranchCommands.CreateBranch;
using Security.Application.Queries.BranchQueries.GetAllBranches;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class BranchController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };

    private readonly ISender _sender;

    public BranchController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<BranchViewModel>>>> GetBranch()
    {
        GetAllBranchesQuery query = new();
        return await _sender.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Response<BranchViewModel>>> CreateBranch([FromBody] CreateBranchCommand command)
    {
        Response<BranchViewModel> response = await _sender.Send(command);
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
