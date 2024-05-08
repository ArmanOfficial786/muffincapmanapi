using Security.Domain.Entities;
using Shared.Application.ViewModel.QueryViewModels;

namespace Onboarding.Application.Queries.UserRegistrationQueries.GetAllUserRegistration;
public class GetAllUserRegistrationQueryHandler : IRequestHandler<GetAllUserRegistrationQuery, Response<List<UserRegistrationQueryViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllUserRegistrationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<UserRegistrationQueryViewModel>>> Handle(GetAllUserRegistrationQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();  

            var userReg = await userRepo
               .GetListAsync<UserRegistrationQueryViewModel>(x => x.ToDate == null, null, true, cancellationToken);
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
