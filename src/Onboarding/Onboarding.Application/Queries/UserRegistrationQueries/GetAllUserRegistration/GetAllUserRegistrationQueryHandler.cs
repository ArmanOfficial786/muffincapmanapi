namespace Onboarding.Application.Queries.UserRegistrationQueries.GetAllUserRegistration;
public class GetAllUserRegistrationQueryHandler : IRequestHandler<GetAllUserRegistrationQuery, Response<List<UserRegistrationQueryViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public GetAllUserRegistrationQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Response<List<UserRegistrationQueryViewModel>>> Handle(GetAllUserRegistrationQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();

            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var userReg = await userRepo
               .GetListAsync<UserRegistrationQueryViewModel>(x => x.ToDate == null && x.Scheme.Company.Id == companyId, null, true, cancellationToken);
            if (userReg == null)
                return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.NotFound);
            return Response<List<UserRegistrationQueryViewModel>>.SuccessResponse(userReg);
        }
        catch (Exception ex)
        {
            return Response<List<UserRegistrationQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
