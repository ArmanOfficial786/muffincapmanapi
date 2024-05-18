namespace Onboarding.Application.Queries.UserRegistrationQueries.GetUserRegistrationById;
public class GetUserRegistrationByIdQueryHandler : IRequestHandler<GetUserRegistrationByIdQuery, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserRegistrationByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<UserRegistrationQueryViewModel>> Handle(GetUserRegistrationByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();

            var userReg = await userRepo
               .GetSingleOrDefaultAsync<UserRegistrationQueryViewModel>(x => x.SubmissionNo == request.submissionNo && x.ToDate == null, true, cancellationToken);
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
