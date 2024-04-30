using MediatR;
using Security.Application.Commands.CompanyCommands.CreateCompany;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
//[Authorize]
public class CompanyController : ControllerBase
{
    private readonly ISender _sender;
    public CompanyController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<Response<CompanyViewModel>> CreateCompany([FromBody] CreateCompanyCommand command)
    {
        return await _sender.Send(command);
    }


}

