using Shared.Domain.Events;

namespace Onboarding.Application.Commands.UserRegistrationCommands.SubmitUserRegistration;
public class SubmitUserRegistrationCommandHandler : IRequestHandler<SubmitUserRegistrationCommand, Response<UserRegistrationQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public SubmitUserRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<UserRegistrationQueryViewModel>> Handle(SubmitUserRegistrationCommand request, CancellationToken cancellationToken)
    {
        var userRegRepo = _unitOfWork.Repository<UserRegistration>();
        var userReg = await userRegRepo.GetSingleOrDefaultAsync(x => x.SubmissionNo == request.SubmissionNo, false, cancellationToken: cancellationToken);
        if (userReg == null)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
        }

        userReg.Submit();

        var evt = new RequestCreateEvent(ModuleEnum.KYC, userReg.Id);
        userReg.AddDomainEvent(evt);

        _unitOfWork.SaveChanges();
        var userVM = _mapper.Map<UserRegistrationQueryViewModel>(userReg);
        return Response<UserRegistrationQueryViewModel>.SuccessResponse(userVM, "Successfully Submitted");
    }
}
