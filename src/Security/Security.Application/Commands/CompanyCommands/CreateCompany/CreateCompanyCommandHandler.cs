using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Security.Application.EventHandler;

namespace Security.Application.Commands.CompanyCommands.CreateCompany;
public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Response<CompanyViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<CreateCompanyCommand> _logger;
    private readonly IMediator _mediator;

    public CreateCompanyCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<User> userManager,
        ILogger<CreateCompanyCommand> logger, IMediator mediator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userManager = userManager;
        _logger = logger;
        _mediator = mediator;
    }

    public async Task<Response<CompanyViewModel>> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var companyRepo = _unitOfWork.Repository<Company>();
            var userStatusRepo = _unitOfWork.Repository<UserStatus>();

            Company company = new(
                request.EngName,
                request.NepName,
                request.EngAddress,
                request.NepAddress,
                request.Phone1,
                request.Phone2,
                request.Email,
                request.Url,
                request.Pan,
                request.RegNo);

            Agent agent = new("Main Agent", "प्रमुख एजेन्ट", request.EngAddress, request.NepAddress, request.Pan, request.RegNo, true, "main-agent", null, company);
            Branch branch = new("Main Branch", "मु्ख्य शाखा", request.EngAddress, request.NepAddress, agent, true, null);

            agent.AddBranch(branch);
            company.AddAgent(agent);

            companyRepo.Insert(company);

            User user = new(company, request.MainUserUsername, "Main", null, "User", request.MainUserEmail, request.MainUserContact, null);
            user.AddToBranch(branch);

            var evt = new UserCreatedEvent(user.FullName, user.Email!, "");
            await _mediator.Publish(evt);
            await _userManager.CreateAsync(user, "Test@123");
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<CompanyViewModel>.SuccessResponse(_mapper.Map<CompanyViewModel>(company));
        }
        catch (Exception ex)
        {
            _logger.LogError("An Error Occured on {} with Request {}", nameof(CreateCompanyCommand), request.ToString());
            return Response<CompanyViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
