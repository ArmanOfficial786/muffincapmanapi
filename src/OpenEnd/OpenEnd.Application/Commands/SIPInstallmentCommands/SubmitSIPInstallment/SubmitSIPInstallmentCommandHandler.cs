namespace OpenEnd.Application.Commands.SIPInstallmentCommands.SubmitSIPInstallment;
public class SubmitSIPInstallmentCommandHandler : IRequestHandler<SubmitSIPInstallmentCommand, Response<SIPInstallmentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public SubmitSIPInstallmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<SIPInstallmentViewModel>> Handle(SubmitSIPInstallmentCommand request, CancellationToken cancellationToken)
    {
        var sIPInstallmentRepo = _unitOfWork.Repository<SIPInstallment>();
        var sIPInstallmentReg = sIPInstallmentRepo
            .GetAll(x => x.Id == request.Id)
            .FirstOrDefault();
        if (sIPInstallmentReg == null)
        {
            return Response<SIPInstallmentViewModel>.FailureResponse(Errors.NotFound);
        }
        sIPInstallmentReg.Terminate();
        var remarks = "SIP Payment";
        var evt = new RequestCreateEvent(
            ModuleEnum.FundCollection,
            sIPInstallmentReg.Id,
            remarks
        );        
        sIPInstallmentReg.AddDomainEvent(evt);
        _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
        var userVM = _mapper.Map<SIPInstallmentViewModel>(sIPInstallmentReg);
        return Response<SIPInstallmentViewModel>.SuccessResponse(userVM, "Successfully Submitted");
    }
}
