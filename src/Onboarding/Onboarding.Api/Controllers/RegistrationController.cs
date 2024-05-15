namespace Onboarding.Api.Controllers;

[ApiController]
[Route("onboarding/[controller]")]
public class RegistrationController : ControllerBase
{
    private ISender _sender;


    public RegistrationController(ISender sender)
    {
        _sender = sender;
    }
    //get by id to check if it already exists!
    [HttpGet]
    public async Task<Response<List<UserRegistrationQueryViewModel>>> Get()
    {
        return await _sender.Send(new GetAllUserRegistrationQuery());
    }
    [HttpGet("{SubmissionNo}")]
    public async Task<Response<UserRegistrationQueryViewModel>> GetBySubmissionNo(long submissionNo)
    {
        return await _sender.Send(new GetUserRegistrationByIdQuery(submissionNo));
    }
    [HttpPost]
    public async Task<Response<List<UserRegistrationQueryViewModel>>> Save([FromBody] CreateUserRegistrationCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<Response<UserRegistrationQueryViewModel>> Submit([FromBody] SubmitUserRegistrationCommand request)
    {
        return await _sender.Send(request);
    }
}
