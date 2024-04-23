using MediatR;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
public class UserController : ControllerBase
{
    private readonly ISender _sender;

    public UserController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpPost]
    public ActionResult<Response<UserViewModel>> save()
    {
        return Created("", new Response<UserViewModel>());
    }

    [HttpPut]
    public IActionResult Update()
    {
        return Ok();
    }
    [HttpDelete]
    public IActionResult Delete()
    {
        return Ok();
    }
}






