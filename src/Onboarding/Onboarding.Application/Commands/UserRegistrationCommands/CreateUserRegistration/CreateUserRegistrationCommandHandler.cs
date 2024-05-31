namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler : IRequestHandler<CreateUserRegistrationCommand, Response<List<UserRegistrationQueryViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public CreateUserRegistrationCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Response<List<UserRegistrationQueryViewModel>>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var scheme = schemeRepo.GetById(request.SchemeId);
            if (scheme == null)
            {
                return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.NotFound);
            }
            //var agent = agentRepo.GetById(request.AgentId);
            Guid agentId = _currentUserService.AgentId ?? throw new UnauthorizedAccessException();
            var agent = agentRepo.GetById(agentId);
            if (agent == null)
            {
                return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.NotFound);
            }
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0,
                0, scheme, agent);
            userRepo.Insert(entity);
            _unitOfWork.SaveChanges();
            await Task.Delay(0, cancellationToken);
            var users = await userRepo.GetListAsync<UserRegistrationQueryViewModel>(x => x.ToDate == null);
            return Response<List<UserRegistrationQueryViewModel>>.SuccessResponse(users, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
