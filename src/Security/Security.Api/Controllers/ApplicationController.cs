using MediatR;
using Security.Application.Queries.ApplicationQueries.GetAllApplications;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class ApplicationController : ControllerBase
{
    private readonly ISender _sender;
    public ApplicationController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public async Task<ActionResult<Response<List<ApplicationViewModel>>>> Get()
    {
        GetAllApplicationsQuery query = new();
        return await _sender.Send(query);
    }
}

