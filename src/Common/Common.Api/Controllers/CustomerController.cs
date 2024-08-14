using Common.Application.Queries.Customers;

namespace Common.Api.Controllers;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class CustomerController
{
    private readonly ISender _sender;
    public CustomerController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public async Task<Response<CustomerViewModel>> GetCustomerDetail()
    {
        return await _sender.Send(new GetCustomerByIdQuery());
    }
}
