using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MutualFund.Application.Commands.NavCommand.CreateNav;
using MutualFund.Application.ViewModals.MutualNav;
using MutualFund.Application.ViewModals.MutualScheme;

namespace MutualFund.Api.Controllers.Nav;

[ApiController]
[Route("MutualFund/[controller]")]
//[Authorize]
public class NavController:ControllerBase
{
    private readonly ISender _sender;

public NavController(ISender sender)
{
    _sender = sender;
}
    [HttpPost]
    public async Task<ActionResult<Response<NavViewModel>>> SaveNav(CreateNavCommand request)
    {
        Response<NavViewModel> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;

    }
}
