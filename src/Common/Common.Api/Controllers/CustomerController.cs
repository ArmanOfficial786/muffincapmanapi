using Common.Application.Queries.Customer;
using Shared.Application.ViewModel.QueryViewModels;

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
    [HttpGet("Id")]
    public async Task<Response<UserRegistrationQueryViewModel>> GetCustomerDetail(Guid id)
    {
        return await _sender.Send(new GetCustomerByIdQuery(id));
    }
}
