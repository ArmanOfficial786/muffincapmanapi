namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler : IRequestHandler<CreateUserRegistrationCommand, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<UserRegistrationQueryViewModel>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var scheme = schemeRepo.GetById(request.SchemeId);
            if (scheme == null)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var agent = agentRepo.GetById(request.AgentId);
            if (agent == null)
            {
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0,
                0, scheme, agent);
            userRepo.Insert(entity);
            _unitOfWork.SaveChanges();
            await Task.Delay(0, cancellationToken);
            var usersVM = _mapper.Map<UserRegistrationQueryViewModel>(entity);
            return Response<UserRegistrationQueryViewModel>.SuccessResponse(usersVM, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
