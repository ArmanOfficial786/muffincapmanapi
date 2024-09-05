using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Queries;
using Payment.Application.ViewModel;
using Payment.Domain.Entities;

[ApiController]
[Route("payment/[controller]")]
public class PaymentDetailController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentDetailController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaymentDetailViewModel>> GetPaymentDetail([FromQuery]string payload)
    {
        try
        {
            var query = new GetPaymentDetailQuery(payload);
            
            var viewModel = await _mediator.Send(query);

            return viewModel;

        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
