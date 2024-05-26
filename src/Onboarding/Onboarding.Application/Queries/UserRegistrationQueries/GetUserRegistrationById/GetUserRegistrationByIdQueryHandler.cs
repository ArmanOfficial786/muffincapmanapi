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
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            var userReg = await userRepo
               .GetSingleOrDefaultAsync<UserRegistrationQueryViewModel>(x => x.SubmissionNo == request.submissionNo
               && x.ToDate == null && x.Company == company, true, cancellationToken);
            if (userReg == null)
                return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
            var view = _mapper.Map<UserRegistrationQueryViewModel>(userReg);
            await Task.Delay(0, cancellationToken);
            return Response<UserRegistrationQueryViewModel>.SuccessResponse(view);
        }
        catch (Exception ex)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
