namespace Onboarding.Application.Queries.UserRegistrationQueries.GetAllUserRegistration;
public class GetAllUserRegistrationQueryHandler : IRequestHandler<GetAllUserRegistrationQuery, Response<List<UserRegistrationQueryViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetAllUserRegistrationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<List<UserRegistrationQueryViewModel>>> Handle(GetAllUserRegistrationQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            var userReg = await userRepo
               .GetListAsync<UserRegistrationQueryViewModel>(x => x.ToDate == null && x.Company == company, null, true, cancellationToken);
            if (userReg == null)
                return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.NotFound);
            var view = _mapper.Map<List<UserRegistrationQueryViewModel>>(userReg);
            await Task.Delay(0, cancellationToken);
            return Response<List<UserRegistrationQueryViewModel>>.SuccessResponse(view);
        }
        catch (Exception ex)
        {
            return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
