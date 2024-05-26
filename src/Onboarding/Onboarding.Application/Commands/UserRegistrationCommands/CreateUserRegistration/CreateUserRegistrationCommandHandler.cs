namespace Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
public class CreateUserRegistrationCommandHandler : IRequestHandler<CreateUserRegistrationCommand, Response<List<UserRegistrationQueryViewModel>>>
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

    public async Task<Response<List<UserRegistrationQueryViewModel>>> Handle(CreateUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var scheme = schemeRepo.GetById(request.SchemeId);
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            if (scheme == null)
            {
                return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.NotFound);
            }
            UserRegistration? entity = new(0, request.Boid, request.OtpType ?? 0, request.OtpContact, 0, 0,
                0, company, scheme);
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
