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
        var userReg = userRegRepo
            .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Person)
            .FirstOrDefault();
        if (userReg == null)
        {
            return Response<UserRegistrationQueryViewModel>.FailureResponse(Errors.NotFound);
        }

        userReg.Submit();

        var evt = new RequestCreateEvent(
            ModuleEnum.KYC,
            userReg.Id,
            userReg.SubmissionNo,
            userReg.Person != null ? userReg.Person!.FullName : userReg.Institution!.Name
        );
        userReg.AddDomainEvent(evt);

        _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
        var userVM = _mapper.Map<UserRegistrationQueryViewModel>(userReg);
        return Response<UserRegistrationQueryViewModel>.SuccessResponse(userVM, "Successfully Submitted");
    }
}
