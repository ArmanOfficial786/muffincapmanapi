using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
using OpenEnd.Application.ViewModals;
using Shared.Domain.DTOs;

namespace OpenEnd.Api.Controllers.CustomerSIP;

[ApiController]
[Route("OpenEndSIP/[controller]")]
//[Authorize]
public class CustomerSIPController : ControllerBase
{
    private readonly ISender _sender;

    public CustomerSIPController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<CustomerSIPViewModal>>> SaveCustomerSIP(CreateCustomerSIPCommand request)
    {
        return await _sender.Send(request);
    }
    //[HttpPut]
    //public async Task<ActionResult<Response<CustomerSIPViewModal>>> Updateschemecharge(UpdateNavCommand request)
    //{
    //    return await _sender.Send(request);
    //}
    //[HttpGet]
    //public async Task<ActionResult<Response<List<CustomerSIPViewModal>>>> GetSchemecharge()
    //{
    //    return await _sender.Send(new GetAllNavQuery());
    //}

    //[HttpGet("{Id}")]
    //public async Task<ActionResult<Response<CustomerSIPViewModal>>> GetSchemeCharge(Guid Id)
    //{
    //    GetNavByIdQuery query = new(Id);
    //    return await _sender.Send(query);
    //}

    //[HttpDelete("{Id}")]
    //public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    //{
    //    DeleteNavCommand command = new(Id);
    //    return await _sender.Send(command);
    //}
}
