namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.UpdateInstitution;
public class UpdateInstitutionCommandHandler : IRequestHandler<UpdateInstitutionCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateInstitutionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateInstitutionCommand request, CancellationToken cancellationToken)
    {

        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();

            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution)
                .FirstOrDefault();
            if (userReg == null || userReg.Institution == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);

            var InstitutionToUpdate = userReg.Institution;
            InstitutionToUpdate.UpdateInstitution(request.Name, request.Boid, request.TelNo, request.Pan);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<InstitutionQueryViewModel>.SuccessResponse(_mapper.Map<InstitutionQueryViewModel>(InstitutionToUpdate), Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
