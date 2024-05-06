namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.CreateInstitution;
public class CreateInstitutionCommandHandler:IRequestHandler<CreateInstitutionCommand, Response<InstitutionQueryViewModel>>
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

            UserRegistration? userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution)
                .FirstOrDefault();
            if (userReg == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            DirtyInstitution? institution = new(request.Name, request.Boid, request.TelNo, request.Pan);
            userReg.SetInstitution(institution);
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
