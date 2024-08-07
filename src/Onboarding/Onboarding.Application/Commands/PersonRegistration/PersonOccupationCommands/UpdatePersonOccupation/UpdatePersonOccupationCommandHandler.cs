namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.UpdatePersonOccupation;
public class UpdatePersonOccupationCommandHandler : IRequestHandler<UpdatePersonOccupationCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdatePersonOccupationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatePersonOccupationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var personOccupationRepo = _unitOfWork.Repository<DirtyPersonOccupation>();
            var occupationRepo = _unitOfWork.Repository<OccupationType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Occupations)
                .FirstOrDefault();

            if (userReg == null || userReg.Person == null || userReg.Person.Contacts == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Occupations.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var person = userReg.Person;
            var personOccupations = userReg.Person.Occupations;
            var reqIds = request.Occupations.Select(x => x.Id);
            var occupationToDelete = personOccupations.Where(x => !reqIds.Contains(x.Id));
            if (occupationToDelete != null)
            {
                foreach (var occupation in occupationToDelete)
                {
                    var deleteOccupation = personOccupationRepo.GetById(occupation
                        .Id);
                    deleteOccupation.Terminate();
                }
            }

            foreach (var occupation in request.Occupations)
            {
                var occupationType = occupationRepo.GetById(occupation.OccupationTypeId);
                if (occupationType == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidOccupation);
                }
                if (occupation.Id == null)
                {
                    DirtyPersonOccupation? occupationDetail = new(0, occupation.AnnualIncome, occupationType);
                    person.AddOccupation(occupationDetail);
                }
                else
                {
                    var occupationToUpdate = personOccupations.FirstOrDefault(x => x.Id == occupation.Id);
                    occupationToUpdate.UpdatePersonOccupation(0, occupation.AnnualIncome, occupationType);
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
