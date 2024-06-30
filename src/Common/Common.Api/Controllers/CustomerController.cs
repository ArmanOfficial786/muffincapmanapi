using Common.Application.Queries.Customer;
using Common.Application.ViewModel;

namespace Common.Api.Controllers;
[ApiController]
[Route("common/[controller]")]
//[Authorize]
public class CustomerController
{
    private readonly ISender _sender;
    public CustomerController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet("{id}")]
    public async Task<Response<CustomerViewModel>> GetCustomerDetail(Guid id)
    {
        return await _sender.Send(new GetCustomerByIdQuery(id));
    }
}
