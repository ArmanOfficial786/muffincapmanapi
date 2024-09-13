namespace Onboarding.Application.Queries.UserRegistrationQueries.GetUserRegistrationById;
public class GetUserRegistrationByIdQueryHandler : IRequestHandler<GetUserRegistrationByIdQuery, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetUserRegistrationByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<UserRegistrationQueryViewModel>> Handle(GetUserRegistrationByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var userReg = await userRepo
               .GetSingleOrDefaultAsync<UserRegistrationQueryViewModel>(x => x.Id == request.Id
               && x.ToDate == null && x.Company.Id == companyId, true, cancellationToken);
            if (userReg == null)
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);

            return Response<UserRegistrationQueryViewModel>.SuccessResponse(userReg);
        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
