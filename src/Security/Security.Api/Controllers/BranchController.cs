using MediatR;
using Security.Application.Commands.BranchCommands.CreateBranch;
using Security.Application.Commands.BranchCommands.DeleteBranch;
using Security.Application.Commands.BranchCommands.UpdateBranch;
using Security.Application.Queries.BranchQueries.GetAllBranches;
using Security.Application.Queries.BranchQueries.GetBranchById;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class BranchController : ControllerBase
{
    private readonly ISender _sender;

    public BranchController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("GetList")]
    public async Task<ActionResult<Response<PaginatedData<BranchListViewModel>>>> GetBranch(
        [FromBody] GetAllBranchesQuery request
    )
    {
        return await _sender.Send(request);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<BranchViewModel>>> GetBranch(Guid id)
    {
        GetBranchByIdQuery query = new(id);
        return await _sender.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Response<BranchViewModel>>> CreateBranch(
        [FromBody] CreateBranchCommand command
    )
    {
        var response = await _sender.Send(command);
        return response.Success ? Created("", response) : response;
    }

    [HttpPut]
    public async Task<ActionResult<Response<BranchViewModel>>> UpdateBranch(
        [FromBody] UpdateBranchCommand command
    )
    {
        return await _sender.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteBranch(Guid id)
    {
        DeleteBranchCommand command = new(id);
        return await _sender.Send(command);
    }
}
