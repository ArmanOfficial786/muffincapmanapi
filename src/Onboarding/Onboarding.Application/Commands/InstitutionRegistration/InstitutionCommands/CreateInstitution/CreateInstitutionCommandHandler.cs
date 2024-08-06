namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.CreateInstitution;
public class CreateInstitutionCommandHandler : IRequestHandler<CreateInstitutionCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateInstitutionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(CreateInstitutionCommand request, CancellationToken cancellationToken)
    {

        try
        {
            var institutionRepo = _unitOfWork.Repository<DirtyInstitution>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();

            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo && x.ToDate == null, null, x => x.Institution)
                .FirstOrDefault();
            if (userReg == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            if (userReg.Institution != null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Custom("Institution already exist with given submission no!"));

            DirtyInstitution? institution = new(request.Name, request.Boid, request.TelNo, request.Pan);
            userReg.SetInstitution(institution);
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
